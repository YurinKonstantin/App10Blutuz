using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Rfcomm;
using Windows.Networking.Sockets;
using Windows.Storage.Streams;
using BluetoothManager.Services;

namespace BluetoothManager.Services
{
    public sealed class RfcommServiceOption
    {
        public required string DisplayName { get; init; }
        public required RfcommDeviceService Service { get; init; }
    }

    public sealed class RfcommTerminalSession : IDisposable
    {
        private readonly SemaphoreSlim _lifecycleGate = new(1, 1);
        private readonly SemaphoreSlim _sendGate = new(1, 1);
        private BluetoothDevice? _device;
        private RfcommDeviceService? _service;
        private StreamSocket? _socket;
        private DataWriter? _writer;
        private DataReader? _reader;
        private CancellationTokenSource? _listenCts;
        private bool _disposed;
        private string? _deviceId;
        private int _serviceIndex;
        private int _generation;

        public bool IsConnected => _socket != null && _writer != null;
        public string? ConnectedDeviceName => _device?.Name;
        public string? ConnectedDeviceId => _deviceId;
        public int SelectedServiceIndex => _serviceIndex;

        public event Action<byte[]>? DataReceived;
        public event Action<string>? ConnectionLost;
        public event Action? Disconnected;

        public static async Task<IReadOnlyList<RfcommServiceOption>> DiscoverServicesAsync(string deviceId)
        {
            var device = await BluetoothDevice.FromIdAsync(deviceId);
            if (device == null) return Array.Empty<RfcommServiceOption>();

            try
            {
                var result = await device.GetRfcommServicesAsync(BluetoothCacheMode.Uncached);
                var list = new List<RfcommServiceOption>();
                int i = 0;
                foreach (var svc in result.Services)
                {
                    string name = svc.ServiceId.AsString();
                    try
                    {
                        if (svc.ServiceId == RfcommServiceId.SerialPort)
                            name = "Serial Port (SPP)";
                    }
                    catch { }

                    list.Add(new RfcommServiceOption
                    {
                        DisplayName = $"[{i}] {name}",
                        Service = svc
                    });
                    i++;
                }

                return list;
            }
            catch (Exception ex)
            {
                AppLog.Error("RFCOMM", "DiscoverServicesAsync", ex);
                throw;
            }
            finally
            {
                device.Dispose();
            }
        }

        public async Task ConnectAsync(string deviceId, int serviceIndex = 0)
        {
            await _lifecycleGate.WaitAsync();
            int generation = -1;
            try
            {
                if (_disposed) throw new ObjectDisposedException(nameof(RfcommTerminalSession));

                // Invalidate and dispose any previous socket/listener before touching new state.
                Disconnect(silent: true);
                generation = Volatile.Read(ref _generation);

                var device = await BluetoothDevice.FromIdAsync(deviceId)
                    ?? throw new InvalidOperationException("device_access");
                if (generation != Volatile.Read(ref _generation))
                {
                    device.Dispose();
                    throw new OperationCanceledException("Connection was superseded.");
                }
                _device = device;

                var rfcommServices = await _device.GetRfcommServicesAsync(BluetoothCacheMode.Uncached);
                if (generation != Volatile.Read(ref _generation))
                    throw new OperationCanceledException("Connection was superseded.");
                if (rfcommServices.Services.Count == 0)
                    throw new InvalidOperationException("no_spp");

                if (serviceIndex < 0 || serviceIndex >= rfcommServices.Services.Count)
                    serviceIndex = 0;

                _serviceIndex = serviceIndex;
                _service = rfcommServices.Services[serviceIndex];
                _deviceId = deviceId;

                var socket = new StreamSocket();
                await socket.ConnectAsync(_service.ConnectionHostName, _service.ConnectionServiceName);
                if (generation != Volatile.Read(ref _generation))
                {
                    socket.Dispose();
                    throw new OperationCanceledException("Connection was superseded.");
                }
                _socket = socket;

                var writer = new DataWriter(socket.OutputStream);
                var reader = new DataReader(socket.InputStream) { InputStreamOptions = InputStreamOptions.Partial };
                if (generation != Volatile.Read(ref _generation))
                {
                    writer.Dispose();
                    reader.Dispose();
                    throw new OperationCanceledException("Connection was superseded.");
                }
                _writer = writer;
                _reader = reader;

                var cts = new CancellationTokenSource();
                _listenCts = cts;
                _ = ListenAsync(generation, reader, cts.Token);
            }
            catch (Exception ex)
            {
                if (generation == Volatile.Read(ref _generation))
                    Disconnect(silent: true);
                if (ex is not OperationCanceledException)
                    AppLog.Error("RFCOMM", "ConnectAsync", ex);
                throw;
            }
            finally
            {
                _lifecycleGate.Release();
            }
        }

        public async Task SendAsync(byte[] data)
        {
            await _sendGate.WaitAsync();
            try
            {
                var writer = _writer;
                if (writer == null) throw new InvalidOperationException("not_connected");
                writer.WriteBytes(data);
                await writer.StoreAsync();
            }
            catch (Exception ex)
            {
                AppLog.Error("RFCOMM", "SendAsync", ex);
                throw;
            }
            finally
            {
                _sendGate.Release();
            }
        }

        public async Task SendTextAsync(string text, string lineEnding)
        {
            var payload = Encoding.UTF8.GetBytes(text + lineEnding);
            await SendAsync(payload);
        }

        private async Task ListenAsync(int generation, DataReader reader, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && generation == Volatile.Read(ref _generation))
                {
                    uint bytesRead = await reader.LoadAsync(1024).AsTask(token);
                    if (bytesRead == 0) continue;

                    byte[] buffer = new byte[bytesRead];
                    reader.ReadBytes(buffer);
                    if (generation == Volatile.Read(ref _generation) && !token.IsCancellationRequested)
                        DataReceived?.Invoke(buffer);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                // A disposed reader from the previous session must never tear down the new one.
                if (generation != Volatile.Read(ref _generation) || token.IsCancellationRequested)
                    return;
                AppLog.Error("RFCOMM", "ListenAsync", ex);
                ConnectionLost?.Invoke(ex.Message);
                Disconnect(silent: false);
            }
        }

        public void Disconnect(bool silent = false)
        {
            Interlocked.Increment(ref _generation);

            var cts = _listenCts;
            _listenCts = null;
            try { cts?.Cancel(); } catch { }
            cts?.Dispose();

            var writer = _writer;
            _writer = null;
            try { writer?.DetachStream(); } catch { }
            writer?.Dispose();

            var reader = _reader;
            _reader = null;
            try { reader?.DetachStream(); } catch { }
            reader?.Dispose();

            var socket = _socket;
            _socket = null;
            try { socket?.Dispose(); } catch { }

            var service = _service;
            _service = null;
            try { service?.Dispose(); } catch { }

            var device = _device;
            _device = null;
            try { device?.Dispose(); } catch { }

            if (!silent) Disconnected?.Invoke();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Disconnect(silent: true);
        }

        public static string FormatIncomingBytes(byte[] data)
        {
            try
            {
                string text = Encoding.UTF8.GetString(data);
                if (!string.IsNullOrEmpty(text) &&
                    !text.Any(c => char.IsControl(c) && c != '\r' && c != '\n' && c != '\t'))
                {
                    return text;
                }
            }
            catch { }

            return $"[HEX] {string.Join(" ", data.Select(b => b.ToString("X2")))}\n";
        }

        public static bool TryParseHex(string input, out byte[] bytes)
        {
            bytes = Array.Empty<byte>();
            var cleaned = input.Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                               .Replace(",", " ")
                               .Replace("-", " ");
            var parts = cleaned.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return false;

            try
            {
                bytes = parts.Select(p => Convert.ToByte(p, 16)).ToArray();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

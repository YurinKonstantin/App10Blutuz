using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BluetoothManager.Services
{
    /// <summary>
    /// ETW provider for native Windows diagnostics (Event Viewer / logman / wpr).
    /// No third-party telemetry SDK is used and Bluetooth payloads are never written.
    /// </summary>
    [EventSource(Name = "BlueIDE-Diagnostics")]
    internal sealed class BlueIdeEventSource : EventSource
    {
        public static readonly BlueIdeEventSource Log = new();

        [Event(1000, Level = EventLevel.Error)]
        public void UnhandledException(string operation, string exceptionType, int hresult)
            => WriteEvent(1000, operation, exceptionType, hresult);

        [Event(1100, Level = EventLevel.Error)]
        public void LicenseFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1100, operation, exceptionType, hresult);

        [Event(1200, Level = EventLevel.Error)]
        public void RfcommFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1200, operation, exceptionType, hresult);

        [Event(1300, Level = EventLevel.Error)]
        public void GattFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1300, operation, exceptionType, hresult);

        [Event(1400, Level = EventLevel.Error)]
        public void FileFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1400, operation, exceptionType, hresult);

        [Event(1500, Level = EventLevel.Error)]
        public void MacroFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1500, operation, exceptionType, hresult);

        [Event(1600, Level = EventLevel.Error)]
        public void PurchaseFailure(string operation, string exceptionType, int hresult)
            => WriteEvent(1600, operation, exceptionType, hresult);
    }

    /// <summary>
    /// Local, privacy-conscious diagnostics: native ETW events plus a small rolling log used by
    /// the user-initiated support bundle. Logging must never make an application error worse.
    /// </summary>
    public static class AppLog
    {
        private const string SessionCleanKey = "Diagnostics_SessionClean_v1";
        private static readonly object Gate = new();
        private static readonly UTF8Encoding Utf8NoBom = new(false);
        private static bool _initialized;
        private static string _version = "unknown";
        private static bool _previousSessionEndedUnexpectedly;

        public static string LogDirectory =>
            Path.Combine(LocalSettingsStore.FolderPath, "Logs");

        public static bool PreviousSessionEndedUnexpectedly
        {
            get { lock (Gate) return _previousSessionEndedUnexpectedly; }
        }

        public static void Initialize(string version)
        {
            lock (Gate)
            {
                if (_initialized) return;
                _initialized = true;
                _version = string.IsNullOrWhiteSpace(version) ? "unknown" : version;
            }

            try
            {
                Directory.CreateDirectory(LogDirectory);
                var settings = LocalSettingsStore.Current;
                _previousSessionEndedUnexpectedly =
                    settings.TryGetValue(SessionCleanKey, out var previous) &&
                    previous is bool clean && !clean;
                settings[SessionCleanKey] = false;
                RemoveExpiredLogs();
            }
            catch
            {
                // Diagnostics are best-effort. Never block startup because logging failed.
            }
        }

        public static void MarkCleanExit()
        {
            try
            {
                LocalSettingsStore.Current[SessionCleanKey] = true;
                WriteLocal("clean_exit", "App", "session", null, null);
            }
            catch
            {
                // Ignore cleanup failures.
            }
        }

        public static void Info(string area, string operation, string? detail = null)
            => WriteLocal("info", area, operation, null, detail);

        public static void Error(string area, string operation, Exception? ex, string? detail = null)
        {
            var exceptionType = ex?.GetType().FullName ?? "None";
            var hresult = ex?.HResult ?? 0;
            try
            {
                switch (area)
                {
                    case "License":
                        BlueIdeEventSource.Log.LicenseFailure(operation, exceptionType, hresult);
                        break;
                    case "Purchase":
                        BlueIdeEventSource.Log.PurchaseFailure(operation, exceptionType, hresult);
                        break;
                    case "RFCOMM":
                        BlueIdeEventSource.Log.RfcommFailure(operation, exceptionType, hresult);
                        break;
                    case "GATT":
                    case "BLE":
                        BlueIdeEventSource.Log.GattFailure(operation, exceptionType, hresult);
                        break;
                    case "Files":
                    case "Presets":
                        BlueIdeEventSource.Log.FileFailure(operation, exceptionType, hresult);
                        break;
                    case "Macros":
                    case "Echo":
                        BlueIdeEventSource.Log.MacroFailure(operation, exceptionType, hresult);
                        break;
                    default:
                        BlueIdeEventSource.Log.UnhandledException(operation, exceptionType, hresult);
                        break;
                }
            }
            catch
            {
                // ETW is optional; the local log below is still attempted.
            }

            WriteLocal("error", area, operation, ex, detail);
        }

        public static string CreateSupportPackage()
        {
            string supportDir = Path.Combine(LocalSettingsStore.FolderPath, "Support");
            Directory.CreateDirectory(supportDir);
            string output = Path.Combine(supportDir, $"BlueIDE-diagnostics-{DateTime.UtcNow:yyyyMMdd-HHmmss}.zip");
            if (File.Exists(output)) File.Delete(output);

            using (var archive = ZipFile.Open(output, ZipArchiveMode.Create))
            {
                var logs = Directory.Exists(LogDirectory)
                    ? Directory.GetFiles(LogDirectory, "*.jsonl").OrderByDescending(File.GetLastWriteTimeUtc).Take(10)
                    : Array.Empty<string>();
                foreach (var log in logs)
                    archive.CreateEntryFromFile(log, "logs/" + Path.GetFileName(log), CompressionLevel.Optimal);

                string summary =
                    $"BlueIDE {_version}{Environment.NewLine}" +
                    $"Windows: {Environment.OSVersion.VersionString}{Environment.NewLine}" +
                    $"Architecture: {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}{Environment.NewLine}" +
                    $"UTC: {DateTime.UtcNow:O}{Environment.NewLine}" +
                    $"Previous session ended unexpectedly: {PreviousSessionEndedUnexpectedly}{Environment.NewLine}" +
                    "Privacy: review the files before sending. The log may contain local file paths and exception text;" +
                    " it does not intentionally record Bluetooth payloads." + Environment.NewLine;
                var entry = archive.CreateEntry("diagnostics.txt", CompressionLevel.Optimal);
                using var writer = new StreamWriter(entry.Open(), Utf8NoBom);
                writer.Write(summary);
            }
            return output;
        }

        private static void WriteLocal(string level, string area, string operation, Exception? ex, string? detail)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);
                var record = new
                {
                    timestampUtc = DateTime.UtcNow.ToString("O"),
                    level,
                    area,
                    operation,
                    version = _version,
                    exceptionType = ex?.GetType().FullName,
                    hresult = ex != null ? "0x" + ex.HResult.ToString("X8") : null,
                    detail,
                    stack = ex?.ToString()
                };
                string line = JsonSerializer.Serialize(record) + Environment.NewLine;
                string file = Path.Combine(LogDirectory, $"blueide-{DateTime.UtcNow:yyyyMMdd}.jsonl");
                lock (Gate)
                {
                    File.AppendAllText(file, line, Utf8NoBom);
                }
            }
            catch
            {
                // Logging is best-effort and must never throw into application code.
            }
        }

        private static void RemoveExpiredLogs()
        {
            if (!Directory.Exists(LogDirectory)) return;
            var cutoff = DateTime.UtcNow.AddDays(-14);
            foreach (var file in Directory.GetFiles(LogDirectory, "blueide-*.jsonl"))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < cutoff) File.Delete(file);
                }
                catch
                {
                    // A locked old log is harmless.
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Windows.ApplicationModel;
using Windows.Storage;

namespace BluetoothManager.Services
{
    /// <summary>
    /// LocalSettings gate with a file-backed fallback. On some Windows builds packaged
    /// desktop apps cannot open ApplicationData.Current (UnauthorizedAccessException);
    /// startup and settings must still work.
    /// </summary>
    public sealed class LocalSettingsStore
    {
        private static readonly object Gate = new();
        private static readonly Lazy<LocalSettingsStore> Instance =
            new(() => new LocalSettingsStore());

        private Windows.Foundation.Collections.IPropertySet? _native;
        private Dictionary<string, object?> _values = new(StringComparer.Ordinal);
        private string? _directory;
        private string? _file;

        public static LocalSettingsStore Current => Instance.Value;

        public static string FolderPath => Current.ResolveFolderPath();

        private LocalSettingsStore()
        {
            try
            {
                _native = ApplicationData.Current.LocalSettings.Values;
                try { _native.Count.ToString(); } catch { _native = null; }
            }
            catch
            {
                _native = null;
            }

            if (_native != null)
                return;

            _directory = FindWritableDirectory();
            if (_directory == null)
                return;

            _file = Path.Combine(_directory, "settings.json");
            Load();
        }

        public object? this[string key]
        {
            get => TryGetValue(key, out object? value) ? value : null;
            set => Set(key, value);
        }

        public bool TryGetValue(string key, out object? value)
        {
            if (_native != null)
            {
                try
                {
                    if (_native.TryGetValue(key, out object? nativeValue))
                    {
                        value = nativeValue;
                        return true;
                    }
                    value = null;
                    return false;
                }
                catch
                {
                    _native = null;
                }
            }

            lock (Gate)
                return _values.TryGetValue(key, out value);
        }

        public bool ContainsKey(string key)
        {
            if (TryGetValue(key, out _))
                return true;
            return false;
        }

        private void Set(string key, object? value)
        {
            if (_native != null)
            {
                try
                {
                    _native[key] = value;
                    return;
                }
                catch
                {
                    _native = null;
                }
            }

            lock (Gate)
            {
                _values[key] = value;
                Save();
            }
        }

        private string ResolveFolderPath()
        {
            if (_native != null)
            {
                try { return ApplicationData.Current.LocalFolder.Path; }
                catch { _native = null; }
            }

            if (_directory == null)
            {
                _directory = FindWritableDirectory();
                if (_directory != null && _file == null)
                {
                    _file = Path.Combine(_directory, "settings.json");
                    Load();
                }
            }

            return _directory ?? Path.Combine(AppContext.BaseDirectory, "BlueIDE");
        }

        private static string? FindWritableDirectory()
        {
            var candidates = new List<string>();
            try
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                if (!string.IsNullOrEmpty(local))
                {
                    try
                    {
                        string packageRoot = Path.Combine(local, "Packages", Package.Current.Id.FamilyName);
                        candidates.Add(Path.Combine(packageRoot, "LocalState", "BlueIDE"));
                        candidates.Add(Path.Combine(packageRoot, "LocalCache", "Local", "BlueIDE"));
                        candidates.Add(Path.Combine(packageRoot, "LocalCache", "Roaming", "BlueIDE"));
                    }
                    catch
                    {
                        // Unpackaged or inaccessible package identity.
                    }
                    candidates.Add(Path.Combine(local, "BlueIDE"));
                }
            }
            catch
            {
                // Fall through to the application directory.
            }
            candidates.Add(Path.Combine(AppContext.BaseDirectory, "BlueIDE"));

            foreach (string directory in candidates)
            {
                try
                {
                    Directory.CreateDirectory(directory);
                    string probe = Path.Combine(directory, ".write-" + Guid.NewGuid().ToString("N"));
                    File.WriteAllText(probe, "");
                    File.Delete(probe);
                    return directory;
                }
                catch
                {
                    // Try the next location.
                }
            }

            return null;
        }

        private void Load()
        {
            if (_file == null || !File.Exists(_file))
                return;

            try
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(_file));
                if (loaded == null)
                    return;

                foreach (var pair in loaded)
                {
                    JsonElement item = pair.Value;
                    object? value = item.ValueKind switch
                    {
                        JsonValueKind.String => item.GetString(),
                        JsonValueKind.True => true,
                        JsonValueKind.False => false,
                        JsonValueKind.Number when item.TryGetInt32(out int i) => i,
                        JsonValueKind.Number when item.TryGetInt64(out long l) => l,
                        JsonValueKind.Number => item.GetDouble(),
                        _ => null
                    };
                    _values[pair.Key] = value;
                }
            }
            catch
            {
                // A corrupt settings file falls back to defaults.
            }
        }

        private void Save()
        {
            if (_file == null)
                return;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                File.WriteAllText(_file, JsonSerializer.Serialize(_values));
            }
            catch
            {
                // Keep settings in memory when no writable location is available.
            }
        }
    }
}

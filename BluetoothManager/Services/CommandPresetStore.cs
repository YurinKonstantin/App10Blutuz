using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage;
using BluetoothManager.Services;

namespace BluetoothManager.Services
{
    public sealed class CommandPreset
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public string Payload { get; set; } = "";
        public bool AsHex { get; set; }
        public int DelayMs { get; set; }
    }

    public static class CommandPresetStore
    {
        private const string Key = "CommandPresets_v1";
        private const string HistoryKey = "CommandHistory_v1";
        private const string PresetsFileName = "presets.json";
        private const string BackupFileName = "presets.backup.json";
        private const int MaxPresets = 1000;
        private const int MaxPayloadLength = 8192;
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

        private static string PresetsPath => Path.Combine(LocalSettingsStore.FolderPath, PresetsFileName);
        private static string BackupPath => Path.Combine(LocalSettingsStore.FolderPath, BackupFileName);

        public static List<CommandPreset> LoadPresets()
        {
            try
            {
                if (File.Exists(PresetsPath))
                    return Normalize(JsonSerializer.Deserialize<List<CommandPreset>>(File.ReadAllText(PresetsPath), JsonOptions));

                if (File.Exists(BackupPath))
                    return Normalize(JsonSerializer.Deserialize<List<CommandPreset>>(File.ReadAllText(BackupPath), JsonOptions));

                // One-time migration from the old single LocalSettings string.
                var values = LocalSettingsStore.Current;
                if (values.TryGetValue(Key, out var raw) && raw is string legacyJson && !string.IsNullOrWhiteSpace(legacyJson))
                {
                    var migrated = Normalize(JsonSerializer.Deserialize<List<CommandPreset>>(legacyJson, JsonOptions));
                    if (migrated.Count > 0) SavePresets(migrated);
                    return migrated;
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "LoadPresets", ex);
            }
            return new List<CommandPreset>();
        }

        public static void SavePresets(IEnumerable<CommandPreset> presets)
        {
            try
            {
                string folder = LocalSettingsStore.FolderPath;
                Directory.CreateDirectory(folder);
                string json = JsonSerializer.Serialize(Normalize(presets), JsonOptions);
                string tempPath = PresetsPath + ".tmp";
                File.WriteAllText(tempPath, json);
                if (File.Exists(PresetsPath))
                    File.Copy(PresetsPath, BackupPath, overwrite: true);
                File.Move(tempPath, PresetsPath, overwrite: true);
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "SavePresets", ex);
            }
        }

        public static List<string> LoadHistory()
        {
                var values = LocalSettingsStore.Current;
            if (!values.TryGetValue(HistoryKey, out var raw) || raw is not string json)
                return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "LoadHistory", ex);
                return new List<string>();
            }
        }

        public static void PushHistory(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return;
            try
            {
                var list = LoadHistory();
                list.RemoveAll(x => string.Equals(x, command, StringComparison.Ordinal));
                list.Insert(0, command);
                if (list.Count > 40) list = list.Take(40).ToList();
                LocalSettingsStore.Current[HistoryKey] = JsonSerializer.Serialize(list);
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "PushHistory", ex);
            }
        }

        public static async Task<bool> ExportPresetsAsync()
        {
            try
            {
                var picker = new Windows.Storage.Pickers.FileSavePicker();
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
                picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
                picker.FileTypeChoices.Add("JSON", new[] { ".json" });
                picker.SuggestedFileName = "blueide-presets";

                var file = await picker.PickSaveFileAsync();
                if (file == null) return false;

                await FileIO.WriteTextAsync(file, JsonSerializer.Serialize(LoadPresets(), new JsonSerializerOptions { WriteIndented = true }));
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "ExportPresetsAsync", ex);
                return false;
            }
        }

        public static async Task<bool> ImportPresetsAsync()
        {
            try
            {
                var picker = new Windows.Storage.Pickers.FileOpenPicker();
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
                picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
                picker.FileTypeFilter.Add(".json");

                var file = await picker.PickSingleFileAsync();
                if (file == null) return false;
                var properties = await file.GetBasicPropertiesAsync();
                if (properties.Size > 1_000_000)
                {
                    AppLog.Error("Presets", "ImportPresetsAsync", null, "Preset file exceeds 1 MB limit.");
                    return false;
                }

                string json = await FileIO.ReadTextAsync(file);
                var imported = Normalize(JsonSerializer.Deserialize<List<CommandPreset>>(json, JsonOptions));
                if (imported.Count == 0) return false;

                var existing = LoadPresets();
                foreach (var p in imported)
                {
                    if (existing.Count >= MaxPresets) break;
                    if (existing.All(e => e.Id != p.Id))
                        existing.Add(p);
                }
                SavePresets(existing);
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Error("Presets", "ImportPresetsAsync", ex);
                return false;
            }
        }

        private static List<CommandPreset> Normalize(IEnumerable<CommandPreset>? presets)
        {
            var result = new List<CommandPreset>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            if (presets == null) return result;
            foreach (var preset in presets)
            {
                if (preset == null || result.Count >= MaxPresets) continue;
                string id = string.IsNullOrWhiteSpace(preset.Id) || preset.Id.Length > 64
                    ? Guid.NewGuid().ToString("N") : preset.Id.Trim();
                if (!ids.Add(id)) continue;
                string name = (preset.Name ?? "").Trim();
                string payload = preset.Payload ?? "";
                if (payload.Length > MaxPayloadLength) payload = payload[..MaxPayloadLength];
                if (name.Length > 160) name = name[..160];
                if (name.Length == 0) name = payload.Length > 40 ? payload[..40] : payload;
                result.Add(new CommandPreset
                {
                    Id = id,
                    Name = name,
                    Payload = payload,
                    AsHex = preset.AsHex,
                    DelayMs = Math.Clamp(preset.DelayMs, 0, 600_000)
                });
            }
            return result;
        }
    }
}

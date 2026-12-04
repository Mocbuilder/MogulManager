
using MogulManager.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace MogulManager.Models
{
    [System.Text.Json.Serialization.JsonSerializable(typeof(Mod))]
    internal partial class ModJsonContext : System.Text.Json.Serialization.JsonSerializerContext { }

    public class Mod : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string name = string.Empty;
        private string version = string.Empty;
        private string author = string.Empty;
        private string description = string.Empty;
        private bool isEnabled = true;
        private bool isCompliant = true;
        private List<string> files = new();
        private List<string> dependencies = new();
        private List<string> conflicts = new();

        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }

        public string Version
        {
            get => version;
            set => SetProperty(ref version, value);
        }

        public string Author
        {
            get => author;
            set => SetProperty(ref author, value);
        }

        public string Description
        {
            get => description;
            set => SetProperty(ref description, value);
        }

        public bool IsEnabled
        {
            get => isEnabled;
            set => SetProperty(ref isEnabled, value);
        }

        public bool IsCompliant
        {
            get => isCompliant;
            set => SetProperty(ref isCompliant, value);
        }

        public List<string> Files
        {
            get => files;
            set => SetProperty(ref files, value);
        }

        public List<string> Dependencies
        {
            get => dependencies;
            set => SetProperty(ref dependencies, value);
        }

        public List<string> Conflicts
        {
            get => conflicts;
            set => SetProperty(ref conflicts, value);
        }

        public Mod() { }

        public Mod(string name, string version, string author,
            string description, bool isEnabled, bool isCompliant,
            List<string> files, List<string> dependencies,
            List<string> conflicts)
        {
            Name = name;
            Version = version;
            Author = author;
            Description = description;
            IsEnabled = isEnabled;
            IsCompliant = isCompliant;
            Files = files;
            Dependencies = dependencies;
            Conflicts = conflicts;
        }

        //Trigger the PropertyChanged event for a specific property so that the UI (mainly the MainForm DataGridView) can update automatically
        protected virtual void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public static async Task<Mod> LoadFromJson(string jsonFilePath)
        {
            string jsonContent = await File.ReadAllTextAsync(jsonFilePath);

            return System.Text.Json.JsonSerializer.Deserialize(jsonContent, ModJsonContext.Default.Mod)
                ?? throw new Exception($"Deserialization of Mod Information from JSON failed. JSON-File: {jsonFilePath}");
        }

        public static async Task<Mod> LoadDefaultInfo(string modDirectory)
        {
            return new Mod(
                Path.GetFileName(modDirectory),
                "Unknown",
                "Unknown",
                "No description available.",
                true,
                false,
                await Task.Run(() => Directory.GetFiles(modDirectory).ToList()),
                new List<string>(),
                new List<string>()
            );
        }

        public static List<Mod> GetDependentMods(Mod targetMod, ServiceHandler serviceHandler)
        {
            return serviceHandler.Mods
                .Where(mod => !mod.Name.Equals(targetMod.Name, StringComparison.OrdinalIgnoreCase)
                    && mod.Dependencies.Contains(targetMod.Name, StringComparer.OrdinalIgnoreCase))
                .ToList();
        }

        public static string GetModJsonPath(ServiceHandler serviceHandler, Mod mod)
        {
            if (!mod.IsCompliant)
            {
                throw new InvalidOperationException($"Mod '{mod.Name}' is not compliant, therefore no mod.json path can be determined.");
            }

            string enabledModJsonPath = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins", mod.Name, "mod.json");
            string disabledModJsonPath = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins", mod.Name, "mod.json");
            bool isEnabled = File.Exists(enabledModJsonPath);
            bool isDisabled = File.Exists(disabledModJsonPath);

            if (isEnabled && isDisabled)
            {
                throw new InvalidOperationException($"Mod '{mod.Name}' has manifests in both enabled and disabled directories.");
            }
            if (!isEnabled && !isDisabled)
            {
                throw new FileNotFoundException($"Could not find mod.json for '{mod.Name}' in either the enabled or disabled mod directory.");
            }

            return isEnabled ? enabledModJsonPath : disabledModJsonPath;
        }

    }
}

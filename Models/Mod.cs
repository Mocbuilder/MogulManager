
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

        public static async Task<(bool success, List<string> conflictingMods)> IsModCompatible(string modJsonPath, ServiceHandler serviceHandler)
        {
            try
            {
                Mod newMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);
                // Check for conflicts with other installed mods
                List<string> conflictingMods = new List<string>();
                foreach (var installedMod in serviceHandler.Mods)
                {
                    if (newMod.Conflicts.Contains(installedMod.Name))
                    {
                        conflictingMods.Add(installedMod.Name);
                    }

                    if (installedMod.Conflicts.Contains(newMod.Name) && !conflictingMods.Contains(installedMod.Name))
                    {
                        conflictingMods.Add(installedMod.Name);
                    }
                }
                if (conflictingMods.Count > 0)
                {
                    return (false, conflictingMods);
                }

                return (true, conflictingMods);
            }
            catch (Exception ex)
            {
                return (false, new List<string>());
            }
        }

        public static async Task<(bool success, List<string> conflictingMods)> DoesModHaveDependencies(string modJsonPath, ServiceHandler serviceHandler)
        {
            try
            {
                Mod newMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);
                List<string> missingDependencies = new List<string>();
                foreach (string requiredMod in newMod.Dependencies)
                {
                    if (!serviceHandler.Mods.Any(m => m.Name == requiredMod))
                    {
                        missingDependencies.Add(requiredMod);
                    }
                }
                if (missingDependencies.Count > 0)
                {
                    return (false, missingDependencies);
                }

                return (true, missingDependencies);
            }
            catch
            {
                return (false, new List<string>());
            }
        }

        public static async Task<(bool success, List<string>? dependentMods)> IsModDependency(string modJsonPath, ServiceHandler serviceHandler)
        {
            try
            {
                Mod targetMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);
                List<string> subMods = new List<string>();
                foreach (Mod subMod in serviceHandler.Mods)
                {
                    if (subMod.Dependencies.Contains(targetMod.Name))
                    {
                        subMods.Add(subMod.Name);
                    }
                }
                if (subMods.Count > 0)
                {
                    return (true, subMods);
                }

                return (false, null);
            }
            catch
            {
                return (false, null);
            }
        }

        public static string GetModJsonPath(ServiceHandler serviceHandler, Mod mod)
        {
            if (!mod.IsCompliant)
            {
                throw new InvalidOperationException($"Mod '{mod.Name}' is not compliant, therefore no mod.json path can be determined.");
            }

            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins", mod.Name, "mod.json");
            string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins", mod.Name, "mod.json");

            if (File.Exists(pluginsDirectory))
            {
                return pluginsDirectory;
            }

            if (File.Exists(disabledPluginsDirectory))
            {
                return disabledPluginsDirectory;
            }

            throw new FileNotFoundException($"Could not find mod.json for '{mod.Name}' in either the enabled or disabled mod directory.");
        }

        public static async Task<bool> IsModInstalled(string modJsonPath, ServiceHandler serviceHandler)
        {
            try
            {
                Mod targetMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);
                if (serviceHandler.Mods.Any(m => m.Name == targetMod.Name))
                {
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}

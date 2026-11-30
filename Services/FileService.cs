using MogulManager.Models;
using MogulManager.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MogulManager.Services
{
    public class FileService
    {
        private static readonly JsonSerializerOptions _jsonWriteOptions = new()
        {
            WriteIndented = true
        };

        public static (bool success, string path) SearchForGameDirectory()
        {
            string fileName = "MineMogul.exe";

            string[] potentialLocations = new string[]
            {
                @"C:\Program Files (x86)\Steam\steamapps\common\MineMogul",
                @"C:\Program Files\Steam\steamapps\common\MineMogul",
                @"C:\Program Files (x86)\MineMogul",
                @"C:\Program Files\MineMogul"
            };

            // Search each location for the directory and .exe
            foreach (string location in potentialLocations)
            {
                if (Directory.Exists(location) && File.Exists(Path.Combine(location, fileName)))
                {
                    return (true, location);
                }
            }

            return (false, string.Empty);
        }

        public static bool IsBepInExInstalled(string gameDirectory)
        {
            string pluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            if (!Path.Exists(pluginsDirectory)) return false;
            return true;
        }

        public static void InstallBepInEx(string gameDirectory)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "MogulManager.bepinex.zip";

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                ZipArchive zip = new ZipArchive(stream);
                zip.ExtractToDirectory(gameDirectory, true);
            }

            MessageBox.Show("To complete the BepInEx installation, MineMogul has to be started once. As soon as it comes to the Main Menu you can close it and open MogulManager again.", "BepInEx Installation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = Path.Combine(gameDirectory, "MineMogul.exe"),
                WorkingDirectory = gameDirectory,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden   // if possible to start hidden, otherwise user has to do it himself
            };
            //star the process and close it again after 15 seconds, so that BepInEx can create the necessary files and folders
            Process.Start(startInfo);
            Task.Delay(15000).ContinueWith(t =>
            {
                foreach (var process in Process.GetProcessesByName("MineMogul"))
                {
                    process.Kill();
                }
            });
        }

        public static async Task<List<Mod>> LoadMods(string gameDirectory)
        {
            string pluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");

            if (!Path.Exists(disabledPluginsDirectory))
            {
                Directory.CreateDirectory(disabledPluginsDirectory);
            }
            if (!Path.Exists(pluginsDirectory))
            {
                Directory.CreateDirectory(pluginsDirectory);
            }

            string[] modDirectories = Directory.GetDirectories(pluginsDirectory);
            modDirectories = modDirectories.Concat(Directory.GetDirectories(disabledPluginsDirectory)).ToArray();

            List<Mod> mods = new List<Mod>();

            // Get all mods from subdirectories of the plugins directory
            foreach (string modDirectory in modDirectories)
            {
                // Load mod information from json file or get default info
                string modJsonPath = Path.Combine(modDirectory, "mod.json");

                if (File.Exists(modJsonPath))
                {
                    mods.Add(await Mod.LoadFromJson(modJsonPath));
                }
                else
                {
                    mods.Add(await Mod.LoadDefaultInfo(modDirectory));
                }
            }

            return mods;
        }

        public static async Task<bool> DisableMod(ServiceHandler serviceHandler, Mod mod)
        {   
            (bool success, List<string> dependentMods) dependencyResult = await Mod.IsModDependency(Mod.GetModJsonPath(serviceHandler, mod), serviceHandler);
            if (!dependencyResult.success)
            {
                string message = $"There are mods that depend on {mod.Name}. If you proceed, these mods will also be disabled: {string.Join(",\n", dependencyResult.dependentMods)}";
                DialogResult result = MessageBox.Show(message, "Cannot Disable Mod", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if(result != DialogResult.OK)
                {
                    return false;
                }
            }
            
            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins");

            string specificPluginsDirectory = Path.Combine(pluginsDirectory, mod.Name);
            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);

            Directory.CreateDirectory(specificDisabledPluginDirectory);

            foreach (string relativePath in mod.Files)
            {
                string normalizedRelativePath = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                string sourceFile = Path.Combine(specificPluginsDirectory, normalizedRelativePath);
                string destinationFile = Path.Combine(specificDisabledPluginDirectory, normalizedRelativePath);

                if (!File.Exists(sourceFile))
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);

                File.Move(sourceFile, destinationFile, true);

                DeleteEmptyParentDirectories(Path.GetDirectoryName(sourceFile), stopAtDirectory: pluginsDirectory);
            }

            string modJsonRelative = mod.Files
                .FirstOrDefault(f => Path.GetFileName(f).Equals("mod.json", StringComparison.OrdinalIgnoreCase))
                ?? throw new FileNotFoundException("mod.json not found in mod.Files");

            string normalizedModJsonRelative = modJsonRelative.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            string modJsonPath = Path.Combine(specificDisabledPluginDirectory, normalizedModJsonRelative);

            JsonNode node;

            try
            {
                string json = File.Exists(modJsonPath) ? File.ReadAllText(modJsonPath) : "{}";
                node = JsonNode.Parse(json) ?? new JsonObject();
            }
            catch (JsonException)
            {
                node = new JsonObject();
            }

            node[nameof(Mod.IsEnabled)] = false;

            File.WriteAllText(modJsonPath, node.ToJsonString(_jsonWriteOptions));

            mod.IsEnabled = false;

            return true;
        }

        public static async Task EnableMod(ServiceHandler serviceHandler, Mod mod)
        {
            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins");

            string specificPluginsDirectory = Path.Combine(pluginsDirectory, mod.Name);
            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);

            foreach (string relativePath in mod.Files)
            {
                string normalizedRelativePath = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                string sourceFile = Path.Combine(specificDisabledPluginDirectory, normalizedRelativePath);
                string destinationFile = Path.Combine(specificPluginsDirectory, normalizedRelativePath);

                if (!File.Exists(sourceFile))
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);

                File.Move(sourceFile, destinationFile, true);

                DeleteEmptyParentDirectories(Path.GetDirectoryName(sourceFile), stopAtDirectory: disabledPluginsDirectory);
            }

            string modJsonRelative = mod.Files
                .FirstOrDefault(f => Path.GetFileName(f).Equals("mod.json", StringComparison.OrdinalIgnoreCase))
                ?? throw new FileNotFoundException("mod.json not found in mod.Files");

            string normalizedModJsonRelative = modJsonRelative.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            string modJsonPath = Path.Combine(specificPluginsDirectory, normalizedModJsonRelative);

            JsonNode node;

            try
            {
                string json = File.Exists(modJsonPath) ? File.ReadAllText(modJsonPath) : "{}";
                node = JsonNode.Parse(json) ?? new JsonObject();
            }
            catch (JsonException)
            {
                node = new JsonObject();
            }

            node[nameof(Mod.IsEnabled)] = true;

            File.WriteAllText(modJsonPath, node.ToJsonString(_jsonWriteOptions));

            mod.IsEnabled = true;
        }

        private static void DeleteEmptyParentDirectories(string? startDirectory, string stopAtDirectory)
        {
            string normalizedStop = Path.GetFullPath(stopAtDirectory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            string? current = startDirectory;

            while (!string.IsNullOrEmpty(current))
            {
                string normalizedCurrent = Path.GetFullPath(current)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                if (string.Equals(normalizedCurrent, normalizedStop, StringComparison.OrdinalIgnoreCase))
                    break;

                if (!Directory.Exists(normalizedCurrent) || Directory.EnumerateFileSystemEntries(normalizedCurrent).Any())
                    break;

                Directory.Delete(normalizedCurrent);
                current = Path.GetDirectoryName(normalizedCurrent);
            }
        }

        public static List<string> DecodeRelativePaths(List<string> Files, string pluginsDirectory)
        {
            List<string> paths = new List<string>();

            foreach (string filePath in Files)
            {
                paths.Add(Path.Combine(pluginsDirectory, filePath));
            }

            return paths;
        }

        public static async Task<(bool success, string message, Mod? newMod)> InstallMod(string modZipPath, ServiceHandler serviceHandler)
        {
            string tempExtractPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            try
            {
                ZipFile.ExtractToDirectory(modZipPath, tempExtractPath);

                string modJsonPath = Path.Combine(tempExtractPath, "mod.json");
                if (!File.Exists(modJsonPath))
                {
                    return (false, "mod.json not found in the mod zip file. The mod is not compliant and cannot be installed via MogulManager.", null);
                }

                bool isInstalledResult = await Mod.IsModInstalled(modJsonPath, serviceHandler).ConfigureAwait(false);
                if (isInstalledResult)
                {
                    return (false, $"A mod with the same name is already installed.", null);
                }

                (bool success, List<string> conflictingMods) resultCompatible = await Mod.IsModCompatible(modJsonPath, serviceHandler).ConfigureAwait(false);
                if (!resultCompatible.success)
                {
                    return (false, $"The mod is not compatible with one or more installed mods: {string.Join(",\n", resultCompatible.conflictingMods)}", null);
                }

                (bool success, List<string> dependenencyMods) resultDependencies = await Mod.DoesModHaveDependencies(modJsonPath, serviceHandler).ConfigureAwait(false);
                if (!resultDependencies.success)
                {
                    return (false, $"The mod requires the following dependencies to be installed: \n{string.Join(",\n", resultDependencies.dependenencyMods)}", null);
                }

                string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
                Mod newMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);

                string modDirectory = Path.Combine(pluginsDirectory, newMod.Name);

                foreach (string file in newMod.Files)
                {
                    string sourceFile = Path.Combine(tempExtractPath, file);
                    string destinationFile = Path.Combine(modDirectory, file);
                    if (!File.Exists(sourceFile))
                    {
                        //Delete modDirectory so as not to leave half-installed mods behind
                        Directory.Delete(modDirectory, true);
                        return (false, $"Required file '{file}' not found in the mod zip. The mod is not compliant and cannot be installed via MogulManager. Please contact the mod author.", null);
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);
                    File.Copy(sourceFile, destinationFile, true);
                }

                return (true, "Mod installed successfully.", newMod);
            }
            finally
            {
                if (Directory.Exists(tempExtractPath))
                {
                    try
                    {
                        Directory.Delete(tempExtractPath, recursive: true);
                    }
                    catch
                    {
                        // Ignore temp cleanup failures (e.g., locked temp files) so they don't mask real errors
                    }
                }
            }
        }

        public static async Task<(bool success, string message)> DeleteMod(Mod mod, ServiceHandler serviceHandler)
        {
            try
            {
                string pluginsDirectory;

                if (mod.IsEnabled)
                {
                    pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
                }
                else
                {
                    pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "disabledPlugins");
                }

                string modDirectory = Path.Combine(pluginsDirectory, mod.Name);
                Directory.Delete(modDirectory, true);

                return (true, "Mod deleted successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to delete mod: {ex.Message}");
            }
        }

        
    }
}

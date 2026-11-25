using MogulManager.Models;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MogulManager.Services
{
    public class FileService
    {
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

        public static void alidateGameDirectory(string gameDirectory)
        {
            string pluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            string[] modDirectories = Directory.GetDirectories(pluginsDirectory);

            if (!Path.Exists(gameDirectory) || !File.Exists(Path.Combine(gameDirectory, "MineMogul.exe"))) throw new Exception("Selected Game Directory doesnt exist or doesnt contain the MineMogul.exe");

            if (!Path.Exists(pluginsDirectory)) throw new Exception("BepInEx is not installed."); //Later ask if user wants to install it (base BepInEx ? or rather prepackaged from nexusmods ?)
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

        public static void DisableMod(string gameDirectory, Mod mod)
        {
            string pluginDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");

            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);

            Directory.CreateDirectory(specificDisabledPluginDirectory);

            foreach (string relativePath in mod.Files)
            {
                string sourceFile = Path.Combine(pluginDirectory, relativePath);
                string destinationFile = Path.Combine(specificDisabledPluginDirectory, relativePath);

                if (!File.Exists(sourceFile))
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);

                File.Move(sourceFile, destinationFile, true);

                // Remove empty parent directories
                string? directory = Path.GetDirectoryName(sourceFile);

                while (directory != null &&
                       directory != pluginDirectory &&
                       Directory.Exists(directory) &&
                       !Directory.EnumerateFileSystemEntries(directory).Any())
                {
                    Directory.Delete(directory);
                    directory = Path.GetDirectoryName(directory);
                }
            }

            // Update mod.json after moving all files
            string modJsonPath = Path.Combine(specificDisabledPluginDirectory, mod.Files
                .First(f => Path.GetFileName(f).Equals("mod.json", StringComparison.OrdinalIgnoreCase)));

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

            File.WriteAllText(modJsonPath, node.ToJsonString());

            mod.IsEnabled = false;
        }

        public static void EnableMod(string gameDirectory, Mod mod)
        {
            string pluginDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");

            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);

            foreach (string relativePath in mod.Files)
            {
                string sourceFile = Path.Combine(specificDisabledPluginDirectory, relativePath);
                string destinationFile = Path.Combine(pluginDirectory, relativePath);

                if (!File.Exists(sourceFile))
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);

                File.Move(sourceFile, destinationFile, true);

                // Remove empty parent directories
                string? directory = Path.GetDirectoryName(sourceFile);

                while (directory != null &&
                       directory != specificDisabledPluginDirectory &&
                       Directory.Exists(directory) &&
                       !Directory.EnumerateFileSystemEntries(directory).Any())
                {
                    Directory.Delete(directory);
                    directory = Path.GetDirectoryName(directory);
                }
            }

            // Update mod.json after moving all files
            string modJsonPath = Path.Combine(pluginDirectory, mod.Files
                .FirstOrDefault(f => Path.GetFileName(f).Equals("mod.json", StringComparison.OrdinalIgnoreCase))
                ?? throw new FileNotFoundException("mod.json not found in mod.Files"));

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

            File.WriteAllText(modJsonPath, node.ToJsonString());

            mod.IsEnabled = true;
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

        public static (bool success, string message) InstallMod(string modZipPath, ServiceHandler serviceHandler)
        {
            string tempExtractPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            ZipFile.ExtractToDirectory(modZipPath, tempExtractPath);

            // Check if mod.json exists in the extracted files
            if (!File.Exists(Path.Combine(tempExtractPath, "mod.json")))
            {
                return (false, "mod.json not found in the mod zip file. The mod is not compliant and cannot be installed via MogulManager.");
            }

            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
            Mod newMod = Mod.LoadFromJson(Path.Combine(tempExtractPath, "mod.json")).Result;
            //serviceHandler.AddMod(newMod);

            return (true, "Mod installed successfully.");
        }
    }
}

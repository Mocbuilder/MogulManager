using MogulManager.Models;
using System;
using System.Collections.Generic;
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
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");
            Directory.CreateDirectory(disabledPluginsDirectory);
            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);
            Directory.CreateDirectory(specificDisabledPluginDirectory);

            foreach (string filepath in DecodeRelativePaths(mod.Files, Path.Combine(gameDirectory, "BepInEx", "plugins")))
            {
                File.Move(filepath, specificDisabledPluginDirectory);
            }

            JsonNode node;
            string filePath = Path.Combine(specificDisabledPluginDirectory, "mod.json");

            try
            {
                string json = File.Exists(filePath) ? File.ReadAllText(filePath) : "{}";

                node = JsonNode.Parse(json) ?? new JsonObject();
            }
            catch (JsonException)
            {
                node = new JsonObject();
            }

            node["Enabled"] = false;
            mod.IsEnabled = false;
            File.WriteAllText(specificDisabledPluginDirectory, node.ToJsonString());
        }

        public static void EnableMod(string gameDirectory, Mod mod)
        {
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");
            string specificDisabledPluginDirectory = Path.Combine(disabledPluginsDirectory, mod.Name);
            string specificPluginDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins", mod.Name);
            Directory.CreateDirectory(specificPluginDirectory);

            foreach (string filepath in DecodeRelativePaths(mod.Files, specificDisabledPluginDirectory))
            {
                File.Move(filepath, specificPluginDirectory);
            }
            JsonNode node;
            string modJsonPath = Path.Combine(specificPluginDirectory, "mod.json");
            try
            {
                string json = File.Exists(modJsonPath) ? File.ReadAllText(modJsonPath) : "{}";
                node = JsonNode.Parse(json) ?? new JsonObject();
            }
            catch (JsonException)
            {
                node = new JsonObject();
            }
            node["Enabled"] = true;
            mod.IsEnabled = true;
            File.WriteAllText(modJsonPath, node.ToJsonString());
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
    }
}

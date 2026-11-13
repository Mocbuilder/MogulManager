using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MogulManager.Models
{
    public class Mod
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public bool IsEnabled { get; set; } = true;
        public List<string> Files { get; set; }
        public List<string> Dependencies { get; set; }
        public List<string> Conflicts { get; set; }

        public Mod(string name, string version, string author, string description, bool isEnabled, List<string> files, List<string> dependencies, List<string> conflicts)
        {
            Name = name;
            Version = version;
            Author = author;
            Description = description;
            IsEnabled = isEnabled;
            Files = files;
            Dependencies = dependencies;
            Conflicts = conflicts;
        }

        public static async Task<Mod> LoadFromJson(string jsonFilePath)
        {
            // Load the mod information from a JSON file. Example File is under Examples/ExampleMod/mod.json
            string jsonContent = await File.ReadAllTextAsync(jsonFilePath);
            return System.Text.Json.JsonSerializer.Deserialize<Mod>(jsonContent) ?? throw new Exception($"Deserialization of Mod Information from JSON failed. JSON-File: {jsonFilePath}");
        }

        public static async Task<Mod> LoadDefaultInfo(string modDirectory)
        {
            //Read the bare minimun information from the mod directory, for when there is no json file available.
            return new Mod
            (
                Path.GetFileName(modDirectory),
                "Unknown",
                "Unknown",
                "No description available.",
                true,
                await Task.Run(() => Directory.GetFiles(modDirectory).ToList()),
                new List<string>(),
                new List<string>()
            );
        }
    }
}

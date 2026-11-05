using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MogulManager.Services
{
    public class FileService
    {
        public static (bool, string) SearchForGameDirectory()
        {
            string fileName = "MineMogul.exe";

            string[] potentialLocations = new string[]
            {
                @"C:\Program Files (x86)\Steam\steamapps\common\MineMogul",
                @"C:\Program Files\Steam\steamapps\common\MineMogul",
                @"C:\Program Files (x86)\MineMogul",
                @"C:\Program Files\MineMogul"
            };

            foreach (string location in potentialLocations)
            {
                if (Directory.Exists(location) && File.Exists(Path.Combine(location, fileName)))
                {
                    return (true, location);
                }
            }

            return (false, string.Empty);
        }

        public static void LoadMods(string gameDirectory)
        {
            string modsDirectory = Path.Combine(gameDirectory, "Mods");
            if (!Directory.Exists(modsDirectory))
            {
                Directory.CreateDirectory(modsDirectory);
            }
            // Load mods from the Mods directory
            var modFiles = Directory.GetFiles(modsDirectory, "*.mod", SearchOption.AllDirectories);
            foreach (var modFile in modFiles)
            {
                // Process each mod file (e.g., read metadata, load into application, etc.)
                // This is a placeholder for actual mod loading logic.
                Console.WriteLine($"Found mod: {modFile}");
            }
        }
    }
}

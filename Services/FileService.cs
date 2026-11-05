using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MogulManager.Models;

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

        public static async Task/*<List<Mod>>*/ LoadMods(string gameDirectory)
        {
            //Load Mods using the configuration json files or toplevel .dlls
        }
    }
}

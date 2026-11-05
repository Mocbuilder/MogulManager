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
        public List<string> Files { get; set; }
        public List<string> Dependencies { get; set; }
        public List<string> Conflicts { get; set; }

        public Mod(string name, string version, string author, string description, List<string> files, List<string> dependencies, List<string> conflicts)
        {
            Name = name;
            Version = version;
            Author = author;
            Description = description;
            Files = files;
            Dependencies = dependencies;
            Conflicts = conflicts;
        }
    }
}

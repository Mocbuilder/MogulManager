using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MogulManager.Models;

namespace MogulManager.Services
{
    public class ServiceHandler
    {
        public List<Mod> Mods { get; set; } = new List<Mod>();
        public string GameDirectory { get; set; } = string.Empty;

        public ServiceHandler() { }
    }
}

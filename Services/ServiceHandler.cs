using MogulManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MogulManager.Services
{
    public class ServiceHandler
    {
        public MainForm MainForm { get; set; }

        public List<Mod> Mods { get; set; } = new List<Mod>();

        private string _gameDirectory = "";

        public string GameDirectory => _gameDirectory;

        public async Task SetGameDirectoryAsync(string gameDirectory)
        {
            if (string.Equals(_gameDirectory, gameDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string previousDirectory = _gameDirectory;
            _gameDirectory = gameDirectory;
            try
            {
                await ConfigurationService.SaveConfiguration(this);
            }
            catch
            {
                _gameDirectory = previousDirectory;
                throw;
            }
        }

        public ServiceHandler() 
        {
            MainForm = new MainForm(this);
        }

        public async Task AddMods(List<Mod> mods)
        {
            Mods.AddRange(mods);
            await MainForm.UpdateModList();
            await ConfigurationService.SaveConfiguration(this);
        }

        public async Task AddMod(Mod mod)
        {
            Mods.Add(mod);
            await MainForm.UpdateModList();
            await ConfigurationService.SaveConfiguration(this);
        }

        public async Task DeleteMod(Mod mod)
        {
            Mods.Remove(mod);
            await MainForm.UpdateModList();
            await ConfigurationService.SaveConfiguration(this);
        }
    }
}

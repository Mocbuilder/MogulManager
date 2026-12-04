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

        public string GameDirectory
        {
            get => _gameDirectory;
            set => SetProperty(ref _gameDirectory, value);
        }

        private void SetProperty<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            ConfigurationService.SaveConfiguration(this).ConfigureAwait(false);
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

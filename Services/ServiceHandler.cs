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
            ConfigurationService.SaveConfiguration(this);
        }

        public ServiceHandler() 
        {
            MainForm = new MainForm(this);
        }

        public void AddMods(List<Mod> mods)
        {
            Mods.AddRange(mods);
            MainForm.UpdateModList(Mods);
            ConfigurationService.SaveConfiguration(this);
        }

        public void AddMod(Mod mod)
        {
            Mods.Add(mod);
            MainForm.UpdateModList(Mods);
            ConfigurationService.SaveConfiguration(this);
        }

        public void DeleteMod(Mod mod)
        {
            Mods.Remove(mod);
            MainForm.UpdateModList(Mods);
            ConfigurationService.SaveConfiguration(this);
        }
    }
}

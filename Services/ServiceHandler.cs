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

        public ServiceHandler() { }
    }
}

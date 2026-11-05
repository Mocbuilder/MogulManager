using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MogulManager.Forms;
using MogulManager.Services;
using static MogulManager.Services.ConfigurationService;
using static MogulManager.Services.FileService;

namespace MogulManager.Forms
{
    public partial class SplashScreen : Form
    {
        private ServiceHandler _serviceHandler;
        public SplashScreen(ServiceHandler serviceHandler)
        {
            _serviceHandler = serviceHandler;
            InitializeComponent();

            Startup();
        }

        private async void Startup()
        {

            //Check config for Game directory
            string gameDirectory = await GetConfigurationByName("GameDirectory") as string ?? throw new Exception("Conversion of a Config Item failed or the object was of an unexpected type");
            if (!string.IsNullOrEmpty(gameDirectory) && Directory.Exists(gameDirectory))
            {
                // Game directory is valid, proceed with loading mods
                //_serviceHandler.Mods = await LoadMods(gameDirectory);
            }
            else
            {
                // Game directory is invalid or not set, prompt user to select it
                //PromptForGameDirectory();
            }
        }
    }
}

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
using MogulManager.Forms.Popups;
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
        }

        private async void Startup()
        {
            await Task.Delay(2000);

            // Check config for Game directory
            string gameDirectory = await GetConfigurationByName("GameDirectory") as string ?? throw new Exception("Conversion of a Config Item failed or the object was of an unexpected type");
            if (string.IsNullOrEmpty(gameDirectory) || !Directory.Exists(gameDirectory)) // Fixed your directory validation bug (added !)
            {
                // Game directory is invalid or not set, prompt user to select it
                DirectorySelectionForm directorySelectionForm = new DirectorySelectionForm(_serviceHandler, "Select the Game Directory", "MineMogul executable (MineMogul.exe)|MineMogul.exe", "MineMogul.exe");
                if (directorySelectionForm.ShowDialog() != DialogResult.OK)
                {
                    // User cancelled, exit the application or handle accordingly
                    Application.Exit();
                    return;
                }
                gameDirectory = directorySelectionForm.SelectedDirectory;
            }
            _serviceHandler.GameDirectory = gameDirectory;

            // Game directory is valid, proceed with loading mods
            _serviceHandler.Mods = await LoadMods(gameDirectory);

            MainForm mainForm = new MainForm(_serviceHandler);
            mainForm.Show();
            this.Close();
        }

        private void SplashScreen_Shown(object sender, EventArgs e)
        {
            Startup();
        }
    }
}
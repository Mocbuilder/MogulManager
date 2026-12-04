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
            if (string.IsNullOrEmpty(gameDirectory)
                || !Directory.Exists(gameDirectory)
                || !File.Exists(Path.Combine(gameDirectory, "MineMogul.exe")))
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
            await _serviceHandler.SetGameDirectoryAsync(gameDirectory);

            //Check if BepInEx is installed
            if (!IsBepInExInstalled(gameDirectory))
            {
                // BepInEx is not installed, prompt user to install it
                var result = MessageBox.Show("BepInEx is not installed in the selected game directory. Would you like to install it now?", "BepInEx Not Found", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    await InstallBepInEx(gameDirectory);
                }
                else
                {
                    // User chose not to install BepInEx, exit the application or handle accordingly
                    Application.Exit();
                    return;
                }
            }

            // Game directory is valid, proceed with loading mods
            _serviceHandler.Mods = await LoadMods(gameDirectory);
            await _serviceHandler.MainForm.UpdateModList(); //Has to be done because MainForm has to initialise in ServiceHandler before the mods are able to be loaded
            _serviceHandler.MainForm.Show();
            this.Hide();
        }

        private void SplashScreen_Shown(object sender, EventArgs e)
        {
            Startup();
        }
    }
}
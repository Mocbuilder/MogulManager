using MogulManager.Services;
using static MogulManager.Services.ConfigurationService;
using static MogulManager.Services.FileService;

namespace MogulManager
{
    public partial class MainForm : Form
    {
        public ServiceHandler _serviceHandler;

        public MainForm(ServiceHandler _serviceHandler)
        {
            InitializeComponent();
        }

        private async void Startup()
        {

            //Check config for Game directory
            string gameDirectory = await GetConfigurationByName("GameDirectory") as string ?? throw new Exception("Conversion of a Config Item failed or the object was of an unexpected type");
            if (!string.IsNullOrEmpty(gameDirectory) && Directory.Exists(gameDirectory))
            {
                // Game directory is valid, proceed with loading mods
                serviceHandler.Mods = await LoadMods(gameDirectory);
            }
            else
            {
                // Game directory is invalid or not set, prompt user to select it
                PromptForGameDirectory();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}

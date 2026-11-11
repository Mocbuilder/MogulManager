using MogulManager.Services;

namespace MogulManager
{
    public partial class MainForm : Form
    {
        public ServiceHandler _serviceHandler;

        public MainForm(ServiceHandler serviceHandler)
        {
            _serviceHandler = serviceHandler;

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}

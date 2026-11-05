using MogulManager.Services;

namespace MogulManager
{
    public partial class MainForm : Form
    {
        private bool _allowShow = false;
        public ServiceHandler _serviceHandler;

        public MainForm(ServiceHandler serviceHandler)
        {
            _serviceHandler = serviceHandler;

            InitializeComponent();
        }



        protected override void SetVisibleCore(bool value)
        {
            if (!_allowShow)
            {
                base.SetVisibleCore(false);
                return;
            }

            base.SetVisibleCore(value);
        }

        public void ShowWhenReady()
        {
            _allowShow = true;
            Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}

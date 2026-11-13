using MogulManager.Services;
using MogulManager.Models;
using System.Data;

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
            dataGridView_main.DataSource = ParseModsAsDataView(_serviceHandler.Mods);
        }

        private DataView ParseModsAsDataView(List<Mod> mods)
        {
            var dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("Version", typeof(string));
            dataTable.Columns.Add("Author", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            foreach (var mod in mods)
            {
                dataTable.Rows.Add(mod.Name, mod.Version, mod.Author, mod.Description);
            }
            return dataTable.DefaultView;
        }
    }
}

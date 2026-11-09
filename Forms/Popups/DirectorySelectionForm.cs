using MogulManager.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MogulManager.Forms.Popups
{
    public partial class DirectorySelectionForm : Form
    {
        ServiceHandler _serviceHandler;
        string DirectoryName;

        public DirectorySelectionForm(ServiceHandler serviceHandler, string directoryName)
        {
            _serviceHandler = serviceHandler;
            InitializeComponent();
            DirectoryName = directoryName;
        }

        private void DirectorySelectionForm_Load(object sender, EventArgs e)
        {

        }
    }
}

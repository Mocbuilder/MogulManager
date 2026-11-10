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
        string Title;
        string Filter;
        string TargetFile;
        public string SelectedDirectory;

        public DirectorySelectionForm(ServiceHandler serviceHandler, string title, string filter, string targetFile)
        {
            _serviceHandler = serviceHandler;
            Title = title;
            Filter = filter;
            TargetFile = targetFile;
            label_title.Text = Title;
            this.Text = Title;

            var result = FileService.SearchForGameDirectory();

            if (!result.Item1)
            {
                SelectedDirectory = string.Empty;
            }
            else
            {
                SelectedDirectory = result.Item2;
            }

            InitializeComponent();
            Filter = filter;
            TargetFile = targetFile;
        }

        private bool ValidateSelectedPath()
        {
            if (!Path.Exists(SelectedDirectory) || !File.Exists(Path.Combine(SelectedDirectory, TargetFile))) return true;
            else return false;
        }

        private void DirectorySelectionForm_Load(object sender, EventArgs e)
        {

        }

        private void button_cancel_Load(object sender, EventArgs e)
        {

        }

        private void button_folder_Load(object sender, EventArgs e)
        {
            openFileDialog1.Filter = Filter;
            openFileDialog1.FileName = TargetFile;
            openFileDialog1.Title = $"Select {TargetFile}";
            openFileDialog1.CheckFileExists = true;
            openFileDialog1.Multiselect = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SelectedDirectory = Path.GetDirectoryName(openFileDialog1.FileName) ?? string.Empty;
            }
        }

        private void button_select_Load(object sender, EventArgs e)
        {
            if (!ValidateSelectedPath())
            {
                throw new Exception("Selected Path was not valid");
            }

            _serviceHandler.GameDirectory = SelectedDirectory;
        }
    }
}

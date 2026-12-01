using MogulManager.Forms.Popups;
using MogulManager.Models;
using MogulManager.Services;
using System.ComponentModel;
using System.Data;

namespace MogulManager
{
    public partial class MainForm : Form
    {
        public ServiceHandler _serviceHandler;
        private BindingList<Mod> _mods;

        public MainForm(ServiceHandler serviceHandler)
        {
            InitializeComponent();

            label_version.Text = label_version.Text + Program.MogulManagerVersion;

            _serviceHandler = serviceHandler;
            _mods = new BindingList<Mod>(_serviceHandler.Mods);
            dataGridViewMods.DataSource = _mods;

            dataGridViewMods.CurrentCellDirtyStateChanged += dataGridViewMods_CurrentCellDirtyStateChanged;

            dataGridViewMods.CellValueChanged += dataGridViewMods_CellValueChanged;
        }

        private List<Mod> GetSelectedMods()
        {
            return dataGridViewMods.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(row => row.DataBoundItem as Mod)
                .Where(mod => mod != null)
                .ToList()!;
        }

        public async Task UpdateModList()
        {
            _serviceHandler.Mods = await FileService.LoadMods(_serviceHandler.GameDirectory);
            _mods = new BindingList<Mod>(_serviceHandler.Mods);
            dataGridViewMods.DataSource = null;
            dataGridViewMods.DataSource = _mods;
            dataGridViewMods.Refresh();
        }

        private void InitializeModsDataGridView()
        {
            dataGridViewMods.AutoGenerateColumns = false;
            dataGridViewMods.AllowUserToAddRows = false;
            dataGridViewMods.AllowUserToDeleteRows = false;
            dataGridViewMods.ReadOnly = false;

            dataGridViewMods.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMods.MultiSelect = true;

            dataGridViewMods.RowHeadersVisible = false;
            dataGridViewMods.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewMods.Columns.Clear();

            dataGridViewMods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Name",
                DataPropertyName = nameof(MogulManager.Models.Mod.Name),
                ReadOnly = true,
                FillWeight = 100
            });

            dataGridViewMods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Author",
                HeaderText = "Author",
                DataPropertyName = nameof(MogulManager.Models.Mod.Author),
                ReadOnly = true,
                FillWeight = 60
            });

            dataGridViewMods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Version",
                HeaderText = "Version",
                DataPropertyName = nameof(MogulManager.Models.Mod.Version),
                ReadOnly = true,
                FillWeight = 40
            });

            dataGridViewMods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = nameof(MogulManager.Models.Mod.Description),
                ReadOnly = true,
                FillWeight = 150
            });

            dataGridViewMods.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsEnabled",
                HeaderText = "Enabled",
                DataPropertyName = nameof(MogulManager.Models.Mod.IsEnabled),
                ReadOnly = false,
                FillWeight = 35
            });
        }

        private void dataGridViewMods_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dataGridViewMods.IsCurrentCellDirty)
            {
                dataGridViewMods.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private async void dataGridViewMods_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dataGridViewMods.Columns[e.ColumnIndex].Name == "IsEnabled")
            {
                Mod? mod = dataGridViewMods.Rows[e.RowIndex].DataBoundItem as Mod;
                if (mod == null)
                    return;

                if (!mod.IsCompliant)
                {
                    MessageBox.Show($"The mod '{mod.Name}' is not compliant and cannot be disabled.", "Mod Compliance Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dataGridViewMods.CellValueChanged -= dataGridViewMods_CellValueChanged; // Temporarily unsubscribe to avoid recursion
                    dataGridViewMods.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = !mod.IsEnabled;
                    dataGridViewMods.CellValueChanged += dataGridViewMods_CellValueChanged;
                    return;
                }

                //ServiceHandler's Mod Instance is already updated because of the BindingList, so we can just call the FileService to actually enable/disable the mod
                if (mod.IsEnabled)
                {
                    await FileService.EnableMod(_serviceHandler, mod);
                }
                else
                {
                    if (!await FileService.DisableMod(_serviceHandler, mod))
                    {
                        dataGridViewMods.CellValueChanged -= dataGridViewMods_CellValueChanged; // Temporarily unsubscribe to avoid recursion
                        dataGridViewMods.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = !mod.IsEnabled;
                        dataGridViewMods.CellValueChanged += dataGridViewMods_CellValueChanged;
                    }
                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeModsDataGridView();
            MessageBox.Show(
    $"Switch button icon: {button_switchGameDirectory.Icon != null}\n" +
    $"Refresh button icon: {iconButton_refresh.Icon != null}\n" +
    $"Install button icon: {button_installMod.Icon != null}"
);
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private async void button_installMod_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.Filter = "Mod Files (*.zip)|*.zip";
            openFileDialog1.Title = "Select a Mod File";

            if (openFileDialog1.ShowDialog() != DialogResult.OK || string.IsNullOrEmpty(openFileDialog1.FileName))
            {
                return;
            }

            button_installMod.Enabled = false;

            try
            {
                (bool success, string message, Mod? newMod) = await FileService.InstallMod(openFileDialog1.FileName, _serviceHandler);
                if (!success || newMod is null)
                {
                    throw new Exception(message);
                }

                await _serviceHandler.AddMod(newMod);
                await UpdateModList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to install mod: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button_installMod.Enabled = true;
            }
        }

        private async void iconButton_refresh_Click(object sender, EventArgs e)
        {
            await UpdateModList();
        }

        private async void iconButton_deleteMod_Click(object sender, EventArgs e)
        {
            List<Mod> selectedMods = GetSelectedMods();
            Dictionary<Mod, List<string>> modsWithDependencies = new Dictionary<Mod, List<string>>();

            foreach (Mod mod in selectedMods)
            {
                if (!mod.IsCompliant)
                {
                    MessageBox.Show($"Mod '{mod.Name}' is not compliant and cannot be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var resultDependencies = await MogulManager.Models.Mod.IsModDependency(MogulManager.Models.Mod.GetModJsonPath(_serviceHandler, mod).ToString(), _serviceHandler);
                if (resultDependencies.success)
                {
                    modsWithDependencies.Add(mod, resultDependencies.dependentMods);
                }
            }

            if (modsWithDependencies.Any())
            {
                DialogResult resultDependencies = MessageBox.Show("Some mods that you want to delete have dependencies. Are you sure you want to delete them? \n" + string.Join("\n", modsWithDependencies.Select(kvp => $"- {kvp.Key.Name}: {string.Join(", ", kvp.Value)}")), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultDependencies != DialogResult.Yes)
                {
                    return;
                }
            }

            DialogResult resultFinalConfirm = MessageBox.Show("Are you sure you want to delete the selected mods?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resultFinalConfirm == DialogResult.Yes)
            {
                button_installMod.Enabled = false;

                try
                {
                    foreach (var mod in selectedMods)
                    {
                        (bool success, string message) = await FileService.DeleteMod(mod, _serviceHandler);
                        if (!success)
                        {
                            throw new Exception(message);
                        }

                        await _serviceHandler.DeleteMod(mod);
                        await UpdateModList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to delete mod: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    button_installMod.Enabled = true;
                }
            }
        }

        private async void button_switchGameDirectory_Click(object sender, EventArgs e)
        {
            DirectorySelectionForm directorySelectionForm = new DirectorySelectionForm(_serviceHandler, "Select the Game Directory", "MineMogul executable (MineMogul.exe)|MineMogul.exe", "MineMogul.exe");
            if (directorySelectionForm.ShowDialog() == DialogResult.OK)
            {
                _serviceHandler.GameDirectory = directorySelectionForm.SelectedDirectory;
            }

            await UpdateModList();
        }
    }
}

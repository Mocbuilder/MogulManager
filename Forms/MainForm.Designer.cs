namespace MogulManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>a
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tableLayoutPanel_main = new TableLayoutPanel();
            panel_footer1 = new Panel();
            tableLayoutPanel_footer = new TableLayoutPanel();
            iconButton_deleteMod = new MogulManager.Forms.Controls.IconButton();
            iconButton_refresh = new MogulManager.Forms.Controls.IconButton();
            panel_corner = new Panel();
            tableLayoutPanel_corner = new TableLayoutPanel();
            label_version = new Label();
            panel_sidebar = new Panel();
            tableLayoutPanel_sidebar = new TableLayoutPanel();
            button_switchGameDirectory = new MogulManager.Forms.Controls.IconButton();
            button_installMod = new MogulManager.Forms.Controls.IconButton();
            dataGridViewMods = new DataGridView();
            SelectColumn = new DataGridViewCheckBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Mod = new DataGridViewTextBoxColumn();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel_main.SuspendLayout();
            panel_footer1.SuspendLayout();
            tableLayoutPanel_footer.SuspendLayout();
            panel_corner.SuspendLayout();
            tableLayoutPanel_corner.SuspendLayout();
            panel_sidebar.SuspendLayout();
            tableLayoutPanel_sidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMods).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel_main
            // 
            tableLayoutPanel_main.BackColor = Color.FromArgb(32, 32, 32);
            tableLayoutPanel_main.ColumnCount = 2;
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tableLayoutPanel_main.Controls.Add(panel_footer1, 0, 1);
            tableLayoutPanel_main.Controls.Add(panel_corner, 1, 1);
            tableLayoutPanel_main.Controls.Add(panel_sidebar, 1, 0);
            tableLayoutPanel_main.Controls.Add(dataGridViewMods, 0, 0);
            tableLayoutPanel_main.Dock = DockStyle.Fill;
            tableLayoutPanel_main.Location = new Point(0, 0);
            tableLayoutPanel_main.Margin = new Padding(0);
            tableLayoutPanel_main.Name = "tableLayoutPanel_main";
            tableLayoutPanel_main.RowCount = 2;
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanel_main.Size = new Size(819, 457);
            tableLayoutPanel_main.TabIndex = 0;
            // 
            // panel_footer1
            // 
            panel_footer1.BackColor = Color.FromArgb(38, 38, 38);
            panel_footer1.Controls.Add(tableLayoutPanel_footer);
            panel_footer1.Dock = DockStyle.Fill;
            panel_footer1.Location = new Point(3, 322);
            panel_footer1.Name = "panel_footer1";
            panel_footer1.Size = new Size(583, 132);
            panel_footer1.TabIndex = 0;
            // 
            // tableLayoutPanel_footer
            // 
            tableLayoutPanel_footer.ColumnCount = 2;
            tableLayoutPanel_footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_footer.Controls.Add(iconButton_deleteMod, 1, 0);
            tableLayoutPanel_footer.Controls.Add(iconButton_refresh, 0, 0);
            tableLayoutPanel_footer.Dock = DockStyle.Fill;
            tableLayoutPanel_footer.Location = new Point(0, 0);
            tableLayoutPanel_footer.Name = "tableLayoutPanel_footer";
            tableLayoutPanel_footer.RowCount = 1;
            tableLayoutPanel_footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_footer.Size = new Size(583, 132);
            tableLayoutPanel_footer.TabIndex = 2;
            // 
            // iconButton_deleteMod
            // 
            iconButton_deleteMod.AutoSize = true;
            iconButton_deleteMod.BackColor = Color.FromArgb(48, 48, 48);
            iconButton_deleteMod.ButtonText = "";
            iconButton_deleteMod.Dock = DockStyle.Fill;
            iconButton_deleteMod.ForeColor = Color.White;
            iconButton_deleteMod.HoverBackColor = Color.FromArgb(58, 58, 58);
            iconButton_deleteMod.Icon = Properties.Resources.lucide_trash_white;
            iconButton_deleteMod.IconSize = 60;
            iconButton_deleteMod.IconTextSpacing = 0;
            iconButton_deleteMod.Location = new Point(381, 35);
            iconButton_deleteMod.Margin = new Padding(90, 35, 90, 35);
            iconButton_deleteMod.Name = "iconButton_deleteMod";
            iconButton_deleteMod.NormalBackColor = Color.FromArgb(48, 48, 48);
            iconButton_deleteMod.Padding = new Padding(12, 0, 12, 0);
            iconButton_deleteMod.PressedBackColor = Color.FromArgb(65, 65, 65);
            iconButton_deleteMod.Size = new Size(112, 62);
            iconButton_deleteMod.TabIndex = 1;
            iconButton_deleteMod.TextColor = Color.White;
            iconButton_deleteMod.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            iconButton_deleteMod.Click += iconButton_deleteMod_Click;
            // 
            // iconButton_refresh
            // 
            iconButton_refresh.AutoSize = true;
            iconButton_refresh.BackColor = Color.FromArgb(48, 48, 48);
            iconButton_refresh.ButtonText = "";
            iconButton_refresh.Dock = DockStyle.Fill;
            iconButton_refresh.ForeColor = Color.White;
            iconButton_refresh.HoverBackColor = Color.FromArgb(58, 58, 58);
            iconButton_refresh.Icon = Properties.Resources.refresh_cw_white;
            iconButton_refresh.IconSize = 60;
            iconButton_refresh.IconTextSpacing = 0;
            iconButton_refresh.Location = new Point(90, 35);
            iconButton_refresh.Margin = new Padding(90, 35, 90, 35);
            iconButton_refresh.Name = "iconButton_refresh";
            iconButton_refresh.NormalBackColor = Color.FromArgb(48, 48, 48);
            iconButton_refresh.Padding = new Padding(12, 0, 12, 0);
            iconButton_refresh.PressedBackColor = Color.FromArgb(65, 65, 65);
            iconButton_refresh.Size = new Size(111, 62);
            iconButton_refresh.TabIndex = 0;
            iconButton_refresh.TextColor = Color.White;
            iconButton_refresh.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            iconButton_refresh.Click += iconButton_refresh_Click;
            // 
            // panel_corner
            // 
            panel_corner.BackColor = Color.FromArgb(38, 38, 38);
            panel_corner.Controls.Add(tableLayoutPanel_corner);
            panel_corner.Dock = DockStyle.Fill;
            panel_corner.Location = new Point(592, 322);
            panel_corner.Name = "panel_corner";
            panel_corner.Size = new Size(224, 132);
            panel_corner.TabIndex = 1;
            // 
            // tableLayoutPanel_corner
            // 
            tableLayoutPanel_corner.ColumnCount = 1;
            tableLayoutPanel_corner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_corner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_corner.Controls.Add(label_version, 0, 1);
            tableLayoutPanel_corner.Dock = DockStyle.Fill;
            tableLayoutPanel_corner.Location = new Point(0, 0);
            tableLayoutPanel_corner.Name = "tableLayoutPanel_corner";
            tableLayoutPanel_corner.RowCount = 2;
            tableLayoutPanel_corner.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_corner.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_corner.Size = new Size(224, 132);
            tableLayoutPanel_corner.TabIndex = 0;
            // 
            // label_version
            // 
            label_version.Anchor = AnchorStyles.Bottom;
            label_version.AutoSize = true;
            label_version.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label_version.ForeColor = SystemColors.Control;
            label_version.Location = new Point(54, 113);
            label_version.Name = "label_version";
            label_version.Size = new Size(116, 19);
            label_version.TabIndex = 0;
            label_version.Text = "MogulManager v";
            // 
            // panel_sidebar
            // 
            panel_sidebar.BackColor = Color.FromArgb(38, 38, 38);
            panel_sidebar.Controls.Add(tableLayoutPanel_sidebar);
            panel_sidebar.Dock = DockStyle.Fill;
            panel_sidebar.Location = new Point(592, 3);
            panel_sidebar.Name = "panel_sidebar";
            panel_sidebar.Size = new Size(224, 313);
            panel_sidebar.TabIndex = 2;
            // 
            // tableLayoutPanel_sidebar
            // 
            tableLayoutPanel_sidebar.ColumnCount = 1;
            tableLayoutPanel_sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_sidebar.Controls.Add(button_switchGameDirectory, 0, 1);
            tableLayoutPanel_sidebar.Controls.Add(button_installMod, 0, 0);
            tableLayoutPanel_sidebar.Dock = DockStyle.Fill;
            tableLayoutPanel_sidebar.Location = new Point(0, 0);
            tableLayoutPanel_sidebar.Name = "tableLayoutPanel_sidebar";
            tableLayoutPanel_sidebar.RowCount = 3;
            tableLayoutPanel_sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel_sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel_sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel_sidebar.Size = new Size(224, 313);
            tableLayoutPanel_sidebar.TabIndex = 1;
            // 
            // button_switchGameDirectory
            // 
            button_switchGameDirectory.AutoSize = true;
            button_switchGameDirectory.BackColor = Color.FromArgb(48, 48, 48);
            button_switchGameDirectory.ButtonText = "Switch Game Directory";
            button_switchGameDirectory.Dock = DockStyle.Fill;
            button_switchGameDirectory.ForeColor = Color.White;
            button_switchGameDirectory.HoverBackColor = Color.FromArgb(58, 58, 58);
            button_switchGameDirectory.Icon = Properties.Resources.arrow_right_left_white;
            button_switchGameDirectory.Location = new Point(10, 40);
            button_switchGameDirectory.Margin = new Padding(10, 40, 10, 40);
            button_switchGameDirectory.Name = "button_switchGameDirectory";
            button_switchGameDirectory.NormalBackColor = Color.FromArgb(48, 48, 48);
            button_switchGameDirectory.Padding = new Padding(12, 0, 12, 0);
            button_switchGameDirectory.PressedBackColor = Color.FromArgb(65, 65, 65);
            button_switchGameDirectory.Size = new Size(204, 24);
            button_switchGameDirectory.TabIndex = 0;
            button_switchGameDirectory.TextColor = Color.White;
            button_switchGameDirectory.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button_switchGameDirectory.Click += button_switchGameDirectory_Click;
            // 
            // button_installMod
            // 
            button_installMod.AutoSize = true;
            button_installMod.BackColor = Color.FromArgb(48, 48, 48);
            button_installMod.ButtonText = "Install Mod";
            button_installMod.Dock = DockStyle.Fill;
            button_installMod.ForeColor = Color.White;
            button_installMod.HoverBackColor = Color.FromArgb(58, 58, 58);
            button_installMod.Icon = Properties.Resources.lucide_plus_white;
            button_installMod.Location = new Point(10, 40);
            button_installMod.Margin = new Padding(10, 40, 10, 40);
            button_installMod.Name = "button_installMod";
            button_installMod.NormalBackColor = Color.FromArgb(48, 48, 48);
            button_installMod.Padding = new Padding(12, 0, 12, 0);
            button_installMod.PressedBackColor = Color.FromArgb(65, 65, 65);
            button_installMod.Size = new Size(204, 24);
            button_installMod.TabIndex = 0;
            button_installMod.TextColor = Color.White;
            button_installMod.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button_installMod.Click += button_installMod_Click;
            // 
            // dataGridViewMods
            // 
            dataGridViewMods.AllowUserToAddRows = false;
            dataGridViewMods.AllowUserToDeleteRows = false;
            dataGridViewMods.BackgroundColor = SystemColors.ControlDarkDark;
            dataGridViewMods.BorderStyle = BorderStyle.None;
            dataGridViewMods.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMods.Columns.AddRange(new DataGridViewColumn[] { SelectColumn, Status, Mod });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.WindowFrame;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ControlDark;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewMods.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewMods.Dock = DockStyle.Fill;
            dataGridViewMods.Location = new Point(3, 3);
            dataGridViewMods.Name = "dataGridViewMods";
            dataGridViewMods.Size = new Size(583, 313);
            dataGridViewMods.TabIndex = 3;
            // 
            // Select
            // 
            SelectColumn.HeaderText = "Select";
            SelectColumn.Name = "Select";
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // Mod
            // 
            Mod.HeaderText = "Mod";
            Mod.Name = "Mod";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(819, 457);
            Controls.Add(tableLayoutPanel_main);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "MainForm";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            tableLayoutPanel_main.ResumeLayout(false);
            panel_footer1.ResumeLayout(false);
            tableLayoutPanel_footer.ResumeLayout(false);
            tableLayoutPanel_footer.PerformLayout();
            panel_corner.ResumeLayout(false);
            tableLayoutPanel_corner.ResumeLayout(false);
            tableLayoutPanel_corner.PerformLayout();
            panel_sidebar.ResumeLayout(false);
            tableLayoutPanel_sidebar.ResumeLayout(false);
            tableLayoutPanel_sidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMods).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_main;
        private Panel panel_footer1;
        private Panel panel_corner;
        private Panel panel_sidebar;
        private DataGridView dataGridViewMods;
        private DataGridViewCheckBoxColumn SelectColumn;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Mod;
        private Forms.Controls.IconButton button_installMod;
        private OpenFileDialog openFileDialog1;
        private Forms.Controls.IconButton iconButton_refresh;
        private Forms.Controls.IconButton iconButton_deleteMod;
        private TableLayoutPanel tableLayoutPanel_footer;
        private TableLayoutPanel tableLayoutPanel_sidebar;
        private TableLayoutPanel tableLayoutPanel_corner;
        private Label label_version;
        private Forms.Controls.IconButton button_switchGameDirectory;
    }
}

namespace MogulManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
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
            tableLayoutPanel_main = new TableLayoutPanel();
            panel_footer1 = new Panel();
            panel_footer2 = new Panel();
            panel1 = new Panel();
            button_installMod = new MogulManager.Forms.Controls.IconButton();
            dataGridViewMods = new DataGridView();
            Select = new DataGridViewCheckBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Mod = new DataGridViewTextBoxColumn();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel_main.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMods).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel_main
            // 
            tableLayoutPanel_main.BackColor = Color.FromArgb(32, 32, 32);
            tableLayoutPanel_main.ColumnCount = 2;
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel_main.Controls.Add(panel_footer1, 0, 1);
            tableLayoutPanel_main.Controls.Add(panel_footer2, 1, 1);
            tableLayoutPanel_main.Controls.Add(panel1, 1, 0);
            tableLayoutPanel_main.Controls.Add(dataGridViewMods, 0, 0);
            tableLayoutPanel_main.Dock = DockStyle.Fill;
            tableLayoutPanel_main.Location = new Point(0, 0);
            tableLayoutPanel_main.Margin = new Padding(0);
            tableLayoutPanel_main.Name = "tableLayoutPanel_main";
            tableLayoutPanel_main.RowCount = 2;
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanel_main.Size = new Size(764, 457);
            tableLayoutPanel_main.TabIndex = 0;
            // 
            // panel_footer1
            // 
            panel_footer1.BackColor = Color.FromArgb(38, 38, 38);
            panel_footer1.Dock = DockStyle.Fill;
            panel_footer1.Location = new Point(3, 322);
            panel_footer1.Name = "panel_footer1";
            panel_footer1.Size = new Size(528, 132);
            panel_footer1.TabIndex = 0;
            // 
            // panel_footer2
            // 
            panel_footer2.BackColor = Color.FromArgb(38, 38, 38);
            panel_footer2.Dock = DockStyle.Fill;
            panel_footer2.Location = new Point(537, 322);
            panel_footer2.Name = "panel_footer2";
            panel_footer2.Size = new Size(224, 132);
            panel_footer2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(38, 38, 38);
            panel1.Controls.Add(button_installMod);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(537, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(224, 313);
            panel1.TabIndex = 2;
            // 
            // button_installMod
            // 
            button_installMod.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button_installMod.AutoSize = true;
            button_installMod.BackColor = Color.FromArgb(48, 48, 48);
            button_installMod.ButtonText = "Install Mod";
            button_installMod.ForeColor = Color.White;
            button_installMod.HoverBackColor = Color.FromArgb(58, 58, 58);
            button_installMod.Icon = Properties.Resources.lucide_plus_white;
            button_installMod.Location = new Point(44, 9);
            button_installMod.Name = "button_installMod";
            button_installMod.NormalBackColor = Color.FromArgb(48, 48, 48);
            button_installMod.Padding = new Padding(12, 0, 12, 0);
            button_installMod.PressedBackColor = Color.FromArgb(65, 65, 65);
            button_installMod.Size = new Size(137, 58);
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
            dataGridViewMods.Columns.AddRange(new DataGridViewColumn[] { Select, Status, Mod });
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
            dataGridViewMods.Size = new Size(528, 313);
            dataGridViewMods.TabIndex = 3;
            // 
            // Select
            // 
            Select.HeaderText = "Select";
            Select.Name = "Select";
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
            ClientSize = new Size(764, 457);
            Controls.Add(tableLayoutPanel_main);
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            tableLayoutPanel_main.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMods).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_main;
        private Panel panel_footer1;
        private Panel panel_footer2;
        private Panel panel1;
        private DataGridView dataGridViewMods;
        private DataGridViewCheckBoxColumn Select;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Mod;
        private Forms.Controls.IconButton button_installMod;
        private OpenFileDialog openFileDialog1;
    }
}

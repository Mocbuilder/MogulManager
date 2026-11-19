namespace MogulManager.Forms.Popups
{
    partial class DirectorySelectionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel_main = new TableLayoutPanel();
            panel_header = new Panel();
            label_title = new Label();
            panel_footer = new Panel();
            button_select = new MogulManager.Forms.Controls.IconButton();
            button_cancel = new MogulManager.Forms.Controls.IconButton();
            panel_content = new Panel();
            button_folder = new MogulManager.Forms.Controls.IconButton();
            textBox_selectedDirectory = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel_main.SuspendLayout();
            panel_header.SuspendLayout();
            panel_footer.SuspendLayout();
            panel_content.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel_main
            // 
            tableLayoutPanel_main.BackColor = Color.FromArgb(32, 32, 32);
            tableLayoutPanel_main.ColumnCount = 1;
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_main.Controls.Add(panel_header, 0, 0);
            tableLayoutPanel_main.Controls.Add(panel_footer, 0, 2);
            tableLayoutPanel_main.Controls.Add(panel_content, 0, 1);
            tableLayoutPanel_main.Dock = DockStyle.Fill;
            tableLayoutPanel_main.Location = new Point(0, 0);
            tableLayoutPanel_main.Name = "tableLayoutPanel_main";
            tableLayoutPanel_main.RowCount = 3;
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableLayoutPanel_main.Size = new Size(484, 204);
            tableLayoutPanel_main.TabIndex = 0;
            // 
            // panel_header
            // 
            panel_header.BackColor = Color.FromArgb(38, 38, 38);
            panel_header.Controls.Add(label_title);
            panel_header.Dock = DockStyle.Fill;
            panel_header.Location = new Point(3, 3);
            panel_header.Name = "panel_header";
            panel_header.Size = new Size(478, 42);
            panel_header.TabIndex = 0;
            // 
            // label_title
            // 
            label_title.AutoSize = true;
            label_title.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_title.ForeColor = SystemColors.ControlLight;
            label_title.Location = new Point(9, 6);
            label_title.Name = "label_title";
            label_title.Size = new Size(81, 30);
            label_title.TabIndex = 0;
            label_title.Text = "Select ";
            // 
            // panel_footer
            // 
            panel_footer.BackColor = Color.FromArgb(38, 38, 38);
            panel_footer.Controls.Add(button_select);
            panel_footer.Controls.Add(button_cancel);
            panel_footer.Dock = DockStyle.Fill;
            panel_footer.Location = new Point(3, 159);
            panel_footer.Name = "panel_footer";
            panel_footer.Size = new Size(478, 42);
            panel_footer.TabIndex = 1;
            // 
            // button_select
            // 
            button_select.BackColor = Color.FromArgb(0, 120, 215);
            button_select.ButtonText = "Select";
            button_select.ForeColor = Color.White;
            button_select.HoverBackColor = Color.FromArgb(20, 135, 230);
            button_select.Icon = null;
            button_select.IconSize = 0;
            button_select.IconTextSpacing = 0;
            button_select.Location = new Point(309, 3);
            button_select.Name = "button_select";
            button_select.NormalBackColor = Color.FromArgb(0, 120, 215);
            button_select.Padding = new Padding(12, 0, 12, 0);
            button_select.PressedBackColor = Color.FromArgb(0, 95, 175);
            button_select.Size = new Size(77, 36);
            button_select.TabIndex = 1;
            button_select.TextColor = Color.White;
            button_select.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button_select.Click += button_select_Click;
            // 
            // button_cancel
            // 
            button_cancel.BackColor = Color.FromArgb(48, 48, 48);
            button_cancel.ButtonText = "Cancel";
            button_cancel.ForeColor = Color.White;
            button_cancel.HoverBackColor = Color.FromArgb(58, 58, 58);
            button_cancel.Icon = null;
            button_cancel.IconSize = 0;
            button_cancel.IconTextSpacing = 0;
            button_cancel.Location = new Point(392, 3);
            button_cancel.Name = "button_cancel";
            button_cancel.NormalBackColor = Color.FromArgb(48, 48, 48);
            button_cancel.Padding = new Padding(12, 0, 12, 0);
            button_cancel.PressedBackColor = Color.FromArgb(65, 65, 65);
            button_cancel.Size = new Size(77, 36);
            button_cancel.TabIndex = 0;
            button_cancel.TextColor = Color.White;
            button_cancel.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button_cancel.Click += button_cancel_Click;
            // 
            // panel_content
            // 
            panel_content.Controls.Add(button_folder);
            panel_content.Controls.Add(textBox_selectedDirectory);
            panel_content.Dock = DockStyle.Fill;
            panel_content.Location = new Point(3, 51);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(478, 102);
            panel_content.TabIndex = 2;
            // 
            // button_folder
            // 
            button_folder.BackColor = Color.FromArgb(48, 48, 48);
            button_folder.ButtonText = "";
            button_folder.ForeColor = Color.White;
            button_folder.HoverBackColor = Color.FromArgb(58, 58, 58);
            button_folder.Icon = Properties.Resources.folder_white;
            button_folder.IconTextSpacing = 0;
            button_folder.Location = new Point(420, 13);
            button_folder.Name = "button_folder";
            button_folder.NormalBackColor = Color.FromArgb(48, 48, 48);
            button_folder.Padding = new Padding(12, 0, 12, 0);
            button_folder.PressedBackColor = Color.FromArgb(65, 65, 65);
            button_folder.Size = new Size(49, 43);
            button_folder.TabIndex = 1;
            button_folder.TextColor = Color.White;
            button_folder.TextFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button_folder.Click += button_folder_Click;
            // 
            // textBox_selectedDirectory
            // 
            textBox_selectedDirectory.BackColor = Color.FromArgb(48, 48, 48);
            textBox_selectedDirectory.BorderStyle = BorderStyle.FixedSingle;
            textBox_selectedDirectory.ForeColor = SystemColors.ControlLight;
            textBox_selectedDirectory.Location = new Point(9, 22);
            textBox_selectedDirectory.Name = "textBox_selectedDirectory";
            textBox_selectedDirectory.Size = new Size(405, 23);
            textBox_selectedDirectory.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // DirectorySelectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 204);
            ControlBox = false;
            Controls.Add(tableLayoutPanel_main);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DirectorySelectionForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "DirectorySelectionForm";
            TopMost = true;
            tableLayoutPanel_main.ResumeLayout(false);
            panel_header.ResumeLayout(false);
            panel_header.PerformLayout();
            panel_footer.ResumeLayout(false);
            panel_content.ResumeLayout(false);
            panel_content.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_main;
        private Panel panel_header;
        private Label label_title;
        private Panel panel_footer;
        private Panel panel_content;
        private Controls.IconButton button_cancel;
        private Controls.IconButton button_select;
        private Controls.IconButton button_folder;
        private TextBox textBox_selectedDirectory;
        private OpenFileDialog openFileDialog1;
    }
}
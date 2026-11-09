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
            panel1 = new Panel();
            tableLayoutPanel_main.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel_main
            // 
            tableLayoutPanel_main.ColumnCount = 1;
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_main.Controls.Add(panel1, 0, 0);
            tableLayoutPanel_main.Dock = DockStyle.Fill;
            tableLayoutPanel_main.Location = new Point(0, 0);
            tableLayoutPanel_main.Name = "tableLayoutPanel_main";
            tableLayoutPanel_main.RowCount = 3;
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_main.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableLayoutPanel_main.Size = new Size(800, 450);
            tableLayoutPanel_main.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(38, 38, 38);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 76);
            panel1.TabIndex = 0;
            // 
            // DirectorySelectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel_main);
            Name = "DirectorySelectionForm";
            Text = "DirectorySelectionForm";
            Load += DirectorySelectionForm_Load;
            tableLayoutPanel_main.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_main;
        private Panel panel1;
    }
}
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
            tableLayoutPanel_main = new TableLayoutPanel();
            panel_footer1 = new Panel();
            panel_footer2 = new Panel();
            tableLayoutPanel_main.SuspendLayout();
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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(764, 457);
            Controls.Add(tableLayoutPanel_main);
            Margin = new Padding(2, 2, 2, 2);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            tableLayoutPanel_main.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_main;
        private Panel panel_footer1;
        private Panel panel_footer2;
    }
}

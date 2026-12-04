using System.ComponentModel;
using System.Drawing;

namespace MogulManager.Forms.Controls
{
    public class IconButton : UserControl, IButtonControl
    {
        private readonly PictureBox pictureBox;
        private readonly Label label;

        private Color normalColor = Color.FromArgb(48, 48, 48);
        private Color hoverColor = Color.FromArgb(58, 58, 58);
        private Color pressedColor = Color.FromArgb(65, 65, 65);

        private int iconTextSpacing = 10;

        private bool mouseOver;
        private bool mouseDown;

        public IconButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = normalColor;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;

            Height = 58;
            Width = 195;

            Padding = new Padding(12, 0, 12, 0);

            pictureBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.CenterImage,
                BackColor = Color.Transparent,
                Size = new Size(24, 24),
                Margin = new Padding(0)
            };

            label = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI Semibold",
                    10F,
                    FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0)
            };

            Controls.Add(pictureBox);
            Controls.Add(label);

            MouseEnter += IconButton_MouseEnter;
            MouseLeave += IconButton_MouseLeave;
            MouseDown += IconButton_MouseDown;
            MouseUp += IconButton_MouseUp;

            pictureBox.MouseEnter += IconButton_MouseEnter;
            pictureBox.MouseLeave += IconButton_MouseLeave;
            pictureBox.MouseDown += IconButton_MouseDown;
            pictureBox.MouseUp += IconButton_MouseUp;

            label.MouseEnter += IconButton_MouseEnter;
            label.MouseLeave += IconButton_MouseLeave;
            label.MouseDown += IconButton_MouseDown;
            label.MouseUp += IconButton_MouseUp;

            pictureBox.Click += Child_Click;
            label.Click += Child_Click;
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Image? Icon
        {
            get => pictureBox.Image;
            set
            {
                pictureBox.Image = value;
                PerformLayout();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string ButtonText
        {
            get => label.Text;
            set
            {
                label.Text = value;
                PerformLayout();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(24)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int IconSize
        {
            get => pictureBox.Width;
            set
            {
                pictureBox.Size = new Size(value, value);
                PerformLayout();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(10)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int IconTextSpacing
        {
            get => iconTextSpacing;
            set
            {
                iconTextSpacing = value;
                PerformLayout();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color NormalBackColor
        {
            get => normalColor;
            set
            {
                normalColor = value;
                UpdateBackColor();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverBackColor
        {
            get => hoverColor;
            set
            {
                hoverColor = value;
                UpdateBackColor();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PressedBackColor
        {
            get => pressedColor;
            set
            {
                pressedColor = value;
                UpdateBackColor();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Font TextFont
        {
            get => label.Font;
            set
            {
                label.Font = value;
                PerformLayout();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color TextColor
        {
            get => label.ForeColor;
            set
            {
                label.ForeColor = value;
                Invalidate();
            }
        }

        // IButtonControl implementation

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DialogResult DialogResult { get; set; } = DialogResult.None;

        public void NotifyDefault(bool value)
        {
            // Optional:
            // You could change the appearance here when this button
            // becomes the form's default button.
        }

        public void PerformClick()
        {
            if (!Enabled)
                return;

            OnClick(EventArgs.Empty);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (pictureBox == null || label == null)
                return;

            int spacing = IconTextSpacing;

            int totalWidth =
                pictureBox.Width +
                spacing +
                label.Width;

            int availableWidth =
                ClientSize.Width -
                Padding.Left -
                Padding.Right;

            int startX =
                Padding.Left +
                (availableWidth - totalWidth) / 2;

            int iconY =
                (ClientSize.Height - pictureBox.Height) / 2;

            int labelY =
                (ClientSize.Height - label.Height) / 2;

            pictureBox.Location = new Point(startX, iconY);

            label.Location = new Point(
                startX + pictureBox.Width + spacing,
                labelY);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using Pen borderPen = new Pen(
                Color.FromArgb(70, 70, 70));

            e.Graphics.DrawRectangle(
                borderPen,
                0,
                0,
                Width - 1,
                Height - 1);
        }

        private void Child_Click(object? sender, EventArgs e)
        {
            OnClick(e);
        }

        private void IconButton_MouseEnter(
            object? sender,
            EventArgs e)
        {
            mouseOver = true;
            UpdateBackColor();
        }

        private void IconButton_MouseLeave(
            object? sender,
            EventArgs e)
        {
            mouseOver = false;
            mouseDown = false;
            UpdateBackColor();
        }

        private void IconButton_MouseDown(
            object? sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDown = true;
                UpdateBackColor();
            }
        }

        private void IconButton_MouseUp(
            object? sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDown = false;
                UpdateBackColor();
            }
        }

        private void UpdateBackColor()
        {
            if (mouseDown)
                BackColor = pressedColor;
            else if (mouseOver)
                BackColor = hoverColor;
            else
                BackColor = normalColor;
        }
    }
}
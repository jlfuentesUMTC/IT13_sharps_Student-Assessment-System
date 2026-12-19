using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Controls
{
    // Define stat card.
    public class StatCard : CardPanel
    {
        // Keep the controls and form state.
        private readonly Label titleLabel = new Label();
        private readonly Label valueLabel = new Label();
        private readonly Label captionLabel = new Label();

        // Set up the stat card.
        public StatCard()
        {
            Size = new Size(220, 92);
            Margin = new Padding(0, 0, 12, 0);
            titleLabel.AutoSize = false;
            titleLabel.Font = Theme.MetricTitle;
            titleLabel.ForeColor = Theme.Muted;
            titleLabel.UseMnemonic = false;
            titleLabel.AutoEllipsis = true;
            valueLabel.AutoSize = false;
            valueLabel.Font = Theme.MetricValue;
            valueLabel.ForeColor = Theme.Text;
            valueLabel.UseMnemonic = false;
            valueLabel.AutoEllipsis = true;
            captionLabel.AutoSize = false;
            captionLabel.Font = Theme.Small;
            captionLabel.ForeColor = Theme.Muted;
            captionLabel.UseMnemonic = false;
            captionLabel.AutoEllipsis = true;
            Controls.Add(titleLabel);
            Controls.Add(valueLabel);
            Controls.Add(captionLabel);
            ToolTip fullText = new ToolTip();
            // Handle the title label text changed event.
            titleLabel.TextChanged += delegate
            {
                fullText.SetToolTip(titleLabel, titleLabel.Text);
            };
            // Handle the value label text changed event.
            valueLabel.TextChanged += delegate
            {
                fullText.SetToolTip(valueLabel, valueLabel.Text);
            };
            // Handle the caption label text changed event.
            captionLabel.TextChanged += delegate
            {
                fullText.SetToolTip(captionLabel, captionLabel.Text);
            };
            // Handle the disposed event.
            Disposed += delegate
            {
                fullText.Dispose();
            };
            // Handle the resize event.
            Resize += delegate
            {
                LayoutLabels();
            };
            LayoutLabels();
        }

        // Arrange labels.
        private void LayoutLabels()
        {
            int inset = 16;
            int available = Math.Max(1, Width - inset * 2);
            titleLabel.SetBounds(inset, 8, available, 21);
            valueLabel.SetBounds(inset - 2, 28, available + 2, 36);
            captionLabel.SetBounds(inset, 65, available, Math.Max(1, Height - 69));
        }

        // Draw the control.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 12 || Height < 12)
                return;
            using (Pen accent = new Pen(Theme.Accent, 3F))
            {
                accent.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                accent.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                e.Graphics.DrawLine(accent, 6, 14, 6, Height - 14);
            }
        }

        public string Title
        {
            get
            {
                return titleLabel.Text;
            }
            set
            {
                titleLabel.Text = value;
            }
        }
        public string Value
        {
            get
            {
                return valueLabel.Text;
            }
            set
            {
                valueLabel.Text = value;
            }
        }
        public string Caption
        {
            get
            {
                return captionLabel.Text;
            }
            set
            {
                captionLabel.Text = value;
            }
        }
        public Color ValueColor
        {
            get
            {
                return valueLabel.ForeColor;
            }
            set
            {
                valueLabel.ForeColor = value;
            }
        }
    }
}

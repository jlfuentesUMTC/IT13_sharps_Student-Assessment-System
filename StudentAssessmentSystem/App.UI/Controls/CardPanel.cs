using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Controls
{
    // Define card panel.
    public class CardPanel : Panel
    {
        // A gradient is optional and used only for the role-dashboard header.
        public Color? GradientEnd { get; set; }

        // Set up the card panel.
        public CardPanel()
        {
            BackColor = Theme.Surface;
            Padding = new Padding(16);
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        // Handle paint background.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2)
            {
                base.OnPaintBackground(e);
                return;
            }

            Color background = Parent == null || Parent.BackColor.A != 255
                ? Theme.Background : Parent.BackColor;
            using (SolidBrush canvas = new SolidBrush(background))
                e.Graphics.FillRectangle(canvas, ClientRectangle);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath outline = UiHelper.RoundedPath(new RectangleF(0.5F, 0.5F, Width - 1, Height - 1), 9F))
            {
                if (GradientEnd.HasValue)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle,
                        BackColor, GradientEnd.Value, 15F))
                        e.Graphics.FillPath(brush, outline);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(BackColor))
                        e.Graphics.FillPath(brush, outline);
                }
            }
        }

        // Draw the control.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 2 || Height < 2)
                return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath outline = UiHelper.RoundedPath(new RectangleF(0.5F, 0.5F, Width - 1, Height - 1), 9F))
                using (Pen pen = new Pen(GradientEnd.HasValue ? Theme.Primary : Theme.Border))
                    e.Graphics.DrawPath(pen, outline);
        }
    }
}

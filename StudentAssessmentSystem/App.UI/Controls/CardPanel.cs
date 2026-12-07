using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Controls
{
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            BackColor = Color.White;
            Padding = new Padding(16);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Theme.Border))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}

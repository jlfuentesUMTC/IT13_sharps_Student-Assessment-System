using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Controls
{
    public class StatCard : CardPanel
    {
        private readonly Label titleLabel = new Label();
        private readonly Label valueLabel = new Label();
        private readonly Label captionLabel = new Label();

        public StatCard()
        {
            Size = new Size(220, 92);
            Margin = new Padding(0, 0, 12, 0);
            titleLabel.AutoSize = true;
            titleLabel.Font = Theme.Base;
            titleLabel.ForeColor = Theme.Muted;
            titleLabel.Location = new Point(14, 10);
            valueLabel.AutoSize = true;
            valueLabel.Font = Theme.Big;
            valueLabel.ForeColor = Theme.Text;
            valueLabel.Location = new Point(12, 30);
            captionLabel.AutoSize = true;
            captionLabel.Font = Theme.Small;
            captionLabel.ForeColor = Theme.Muted;
            captionLabel.Location = new Point(14, 68);
            Controls.Add(titleLabel);
            Controls.Add(valueLabel);
            Controls.Add(captionLabel);
        }

        public string Title { get { return titleLabel.Text; } set { titleLabel.Text = value; } }
        public string Value { get { return valueLabel.Text; } set { valueLabel.Text = value; } }
        public string Caption { get { return captionLabel.Text; } set { captionLabel.Text = value; } }
        public Color ValueColor { get { return valueLabel.ForeColor; } set { valueLabel.ForeColor = value; } }
    }
}

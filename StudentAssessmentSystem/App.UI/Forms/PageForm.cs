using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class PageForm : BaseForm
    {
        protected readonly Panel bodyPanel = new Panel();
        protected readonly FlowLayoutPanel contentFlow = new FlowLayoutPanel();

        public PageForm()
        {
            BackColor = Theme.Background;
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.AutoScroll = true;
            contentFlow.FlowDirection = FlowDirection.TopDown;
            contentFlow.WrapContents = false;
            contentFlow.AutoSize = true;
            contentFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentFlow.Padding = new Padding(24);
            bodyPanel.Controls.Add(contentFlow);
            Controls.Add(bodyPanel);
            Resize += delegate { ResizeContent(); };
        }

        public virtual string NavKey { get { return GetType().Name; } }

        protected void SetHeader(string title, string subtitle, params Control[] actions)
        {
            Text = title;
            Panel header = new Panel { Height = 68, Margin = new Padding(0, 0, 0, 12) };
            Label titleLabel = new Label { Text = title, Font = Theme.Title, ForeColor = Theme.Text, AutoSize = true, Location = new Point(0, 0) };
            Label subtitleLabel = new Label { Text = subtitle, Font = Theme.Base, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(0, 34) };
            FlowLayoutPanel actionPanel = UiFactory.Row(actions);
            actionPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            actionPanel.Location = new Point(Math.Max(0, contentFlow.Width - actionPanel.PreferredSize.Width - 50), 6);
            header.Controls.Add(titleLabel); header.Controls.Add(subtitleLabel); header.Controls.Add(actionPanel);
            AddBody(header);
        }

        protected void AddBody(Control control)
        {
            control.Width = Math.Max(760, ClientSize.Width - 82);
            contentFlow.Controls.Add(control);
        }

        protected void SampleAction(string action) { ShowInfo(action + " completed (sample data)." ); }

        private void ResizeContent()
        {
            int width = Math.Max(760, bodyPanel.ClientSize.Width - 52);
            contentFlow.Width = width + 48;
            foreach (Control control in contentFlow.Controls) control.Width = width;
        }
    }
}

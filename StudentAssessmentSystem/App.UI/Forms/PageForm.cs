using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;
using App.UI.Controls;

namespace App.UI.Forms
{
    // Show the page screen.
    public class PageForm : BaseForm
    {
        // Keep the controls and form state.
        protected readonly Panel bodyPanel = new Panel();
        protected readonly FlowLayoutPanel contentFlow = new FlowLayoutPanel();
        private readonly HashSet<Control> gridSections = new HashSet<Control>();
        private bool resizeQueued;
        private bool resizingContent;

        // Set up the page.
        public PageForm()
        {
            BackColor = Theme.Background;
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.BackColor = Theme.Background;
            bodyPanel.AutoScroll = true;
            contentFlow.FlowDirection = FlowDirection.TopDown;
            contentFlow.WrapContents = false;
            contentFlow.AutoSize = true;
            contentFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentFlow.Padding = new Padding(24);
            contentFlow.BackColor = Theme.Background;
            bodyPanel.Controls.Add(contentFlow);
            Controls.Add(bodyPanel);
            // Handle the resize event.
            Resize += delegate
            {
                QueueContentResize();
            };
            // Handle the visible changed event.
            VisibleChanged += delegate
            {
                QueueContentResize();
            };
            // Handle the body panel client size changed event.
            bodyPanel.ClientSizeChanged += delegate
            {
                QueueContentResize();
            };
            // Handle the content flow layout event.
            contentFlow.Layout += delegate
            {
                QueueContentResize();
            };
        }

        public virtual string NavKey
        {
            get
            {
                return GetType().Name;
            }
        }

        // Set header.
        protected void SetHeader(string title, string subtitle, params Control[] actions)
        {
            Text = title;
            bool dashboard = this is AdminDashboardForm || this is TeacherDashboardForm || this is StudentDashboardForm;
            CardPanel header = new CardPanel
            {
                Height = dashboard ? 104 : 88,
                Margin = new Padding(0, 0, 0, 16),
                BackColor = dashboard ? Theme.PrimaryDark : Theme.Surface,
                GradientEnd = dashboard ? (Color?)Theme.HeaderEnd : null
            };
            Label titleLabel = new Label
            {
                Text = title, Font = Theme.PageTitle, ForeColor = dashboard ? Color.White : Theme.Text,
                BackColor = Color.Transparent, AutoSize = false, UseMnemonic = false
            };
            Label subtitleLabel = new Label
            {
                Text = subtitle, Font = Theme.Base, ForeColor = dashboard ? Theme.OnNavy : Theme.Muted,
                BackColor = Color.Transparent, AutoSize = false, UseMnemonic = false
            };
            FlowLayoutPanel actionPanel = UiFactory.Row(actions);
            actionPanel.AutoSize = false;
            actionPanel.Visible = actions.Length > 0;
            actionPanel.BackColor = Color.Transparent;
            actionPanel.Dock = DockStyle.None;
            actionPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            header.Controls.Add(actionPanel);

            // Reflow only presentation: all action controls are the same instances
            // supplied by the calling screen, and keep their original event handlers.
            bool arranging = false;
            Action arrange = delegate
            {
                if (arranging || header.Width < 60)
                    return;
                arranging = true;
                // Run the operation and handle any error.
                try
                {
                    int inset = dashboard ? 22 : 18;
                    int inner = Math.Max(1, header.ClientSize.Width - inset * 2);
                    int actionWidth = 0;
                    // Process each action.
                    foreach (Control action in actionPanel.Controls)
                        actionWidth += Math.Max(action.Width, action.PreferredSize.Width) + action.Margin.Horizontal;
                    actionWidth = Math.Min(inner, actionWidth);
                    bool side = actionWidth > 0 && inner - actionWidth - 18 >= 360;
                    int textWidth = side ? inner - actionWidth - 18 : inner;
                    Size titleSize = TextRenderer.MeasureText(titleLabel.Text, titleLabel.Font,
                        new Size(textWidth, 10000), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    Size subtitleSize = TextRenderer.MeasureText(subtitleLabel.Text, subtitleLabel.Font,
                        new Size(textWidth, 10000), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    int titleHeight = Math.Max(31, titleSize.Height + 2);
                    int subtitleHeight = Math.Max(20, subtitleSize.Height + 2);
                    int top = dashboard ? 20 : 15;
                    titleLabel.SetBounds(inset, top, textWidth, titleHeight);
                    subtitleLabel.SetBounds(inset, titleLabel.Bottom + 3, textWidth, subtitleHeight);
                    int bottom = subtitleLabel.Bottom;
                    if (actionWidth > 0)
                    {
                        int rowWidth = 0, rowHeight = 0, rowsHeight = 0;
                        // Process each action.
                        foreach (Control action in actionPanel.Controls)
                        {
                            int cw = Math.Max(action.Width, action.PreferredSize.Width) + action.Margin.Horizontal;
                            int ch = Math.Max(action.Height, action.PreferredSize.Height) + action.Margin.Vertical;
                            if (rowWidth > 0 && rowWidth + cw > actionWidth)
                            {
                                rowsHeight += rowHeight;
                                rowWidth = 0;
                                rowHeight = 0;
                            }
                            rowWidth += cw;
                            rowHeight = Math.Max(rowHeight, ch);
                        }
                        int actionHeight = Math.Max(34, rowsHeight + rowHeight + 2);
                        actionPanel.SetBounds(header.ClientSize.Width - inset - actionWidth,
                            side ? top : bottom + 10, actionWidth, actionHeight);
                        bottom = Math.Max(bottom, actionPanel.Bottom);
                    }
                    header.Height = Math.Max(dashboard ? 104 : 88, bottom + top);
                }
                // Clean up after the operation.
                finally
                {
                    arranging = false;
                }
            };
            // Handle the header size changed event.
            header.SizeChanged += delegate
            {
                arrange();
            };
            AddBody(header);
            arrange();
        }

        // Most pages keep the established minimum; responsive pages may opt out.
        protected virtual int MinimumContentWidth
        {
            get
            {
                return 760;
            }
        }

        // Add body.
        protected void AddBody(Control control)
        {
            control.Width = Math.Max(1, Math.Max(MinimumContentWidth,
                bodyPanel.ClientSize.Width - contentFlow.Padding.Horizontal) - control.Margin.Horizontal);

            // Cards, split panels, tab pages and wizard hosts may contain grids
            // several levels deep. Preserve their designed minimum height.
            if (ContainsGrid(control))
            {
                gridSections.Add(control);
                control.MinimumSize = new Size(control.MinimumSize.Width,
                    Math.Max(control.MinimumSize.Height, control.Height));
            }

            contentFlow.Controls.Add(control);
            QueueContentResize();
        }

        // Handle contains grid.
        private static bool ContainsGrid(Control control)
        {
            if (control is DataGridView)
                return true;
            // Process each child.
            foreach (Control child in control.Controls)
                if (ContainsGrid(child))
                    return true;
            return false;
        }

        // Handle queue content resize.
        protected void QueueContentResize()
        {
            // Coalesce layout notifications; don't resize while an auto-size
            // layout is already running or while the page is being disposed.
            // The report viewer has its own scrollable paper layout.
            if (resizeQueued || resizingContent || !IsHandleCreated || IsDisposed ||
                !Visible || bodyPanel.Parent != this || contentFlow.Parent != bodyPanel)
                return;
            resizeQueued = true;
            BeginInvoke(new MethodInvoker(delegate
            {
                resizeQueued = false;
                if (!IsDisposed && Visible && bodyPanel.Parent == this && contentFlow.Parent == bodyPanel)
                    ResizeContent();
            }));
        }

        // Resize content.
        private void ResizeContent()
        {
            if (resizingContent)
                return;
            Size viewport = bodyPanel.ClientSize;
            if (viewport.Width <= 0 || viewport.Height <= 0)
                return;

            resizingContent = true;
            contentFlow.SuspendLayout();
            // Run the operation and handle any error.
            try
            {
                int width = Math.Max(MinimumContentWidth, viewport.Width - contentFlow.Padding.Horizontal);
                contentFlow.Width = width + contentFlow.Padding.Horizontal;

                var growing = new List<Control>();
                int usedHeight = contentFlow.Padding.Vertical;
                // Process each control.
                foreach (Control control in contentFlow.Controls)
                {
                    int targetWidth = Math.Max(1, width - control.Margin.Horizontal);
                    if (control.Width != targetWidth)
                        control.Width = targetWidth;

                    // VisibleChanged may hide a warning panel or other content.
                    if (!control.Visible)
                        continue;
                    bool grow = gridSections.Contains(control);
                    int height = grow ? control.MinimumSize.Height : control.Height;
                    usedHeight += height + control.Margin.Vertical;
                    if (grow)
                        growing.Add(control);
                }

                int available = Math.Max(0, viewport.Height - usedHeight);
                int perSection = growing.Count == 0 ? 0 : available / growing.Count;
                int remainder = growing.Count == 0 ? 0 : available % growing.Count;
                // Process the items in order.
                for (int i = 0; i < growing.Count; i++)
                {
                    Control section = growing[i];
                    int targetHeight = section.MinimumSize.Height + perSection + (i < remainder ? 1 : 0);
                    if (section.Height != targetHeight)
                        section.Height = targetHeight;
                }
            }
            // Clean up after the operation.
            finally
            {
                contentFlow.ResumeLayout(true);
                resizingContent = false;
            }

            // If a scrollbar appeared or disappeared, fit again to its new viewport.
            if (viewport != bodyPanel.ClientSize)
                QueueContentResize();
        }

    }
}

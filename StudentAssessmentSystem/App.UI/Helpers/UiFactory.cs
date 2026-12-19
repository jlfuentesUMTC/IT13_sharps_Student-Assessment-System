using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Controls;

namespace App.UI.Helpers
{
    // Define ui factory.
    public static class UiFactory
    {
        // Handle label.
        public static Label Label(string text, bool bold = false, Color? color = null)
        {
            return new Label { AutoSize = true, Text = text, Font = bold ? Theme.Bold : Theme.Base,
                ForeColor = color ?? Theme.Text, Margin = new Padding(3, 5, 8, 5) };
        }

        // Handle button.
        public static Button Button(string text, ButtonKind kind = ButtonKind.Secondary, EventHandler click = null)
        {
            Button button = new Button { Text = text, Margin = new Padding(0, 0, 8, 0) };
            UiHelper.StyleButton(button, kind);
            UiHelper.RoundButton(button);
            if (click != null)
                button.Click += click;
            else
                button.Enabled = false;
            return button;
        }

        // Handle nav button.
        public static Button NavButton(string text, string formName, ButtonKind kind = ButtonKind.Secondary)
        {
            return Button(text, kind, delegate
            {
                if (Forms.MainForm.Current != null)
                    Forms.MainForm.Current.ShowPage(formName);
            });
        }

        // Handle row.
        public static FlowLayoutPanel Row(params Control[] controls)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Margin = new Padding(0, 0, 0, 8) };
            panel.Controls.AddRange(controls);
            return panel;
        }

        // Handle stack.
        public static FlowLayoutPanel Stack(params Control[] controls)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown, WrapContents = false, Dock = DockStyle.Fill, Margin = Padding.Empty };
            panel.Controls.AddRange(controls);
            // Process each control.
            foreach (Control control in panel.Controls)
                if (control is DataGridView || control is System.Windows.Forms.DataVisualization.Charting.Chart || control is TableLayoutPanel)
                    control.Dock = DockStyle.None;
            bool fitting = false;
            Action fit = delegate
            {
                if (fitting || panel.Parent == null || panel.AutoSize)
                    return;
                fitting = true;
                // Run the operation and handle any error.
                try
                {
                    FitStackChildren(panel);
                }
                // Clean up after the operation.
                finally
                {
                    fitting = false;
                }
            };
            // Handle the panel layout event.
            panel.Layout += delegate
            {
                fit();
            };
            // Handle the panel size changed event.
            panel.SizeChanged += delegate
            {
                fit();
            };
            return panel;
        }

        // Handle grid stack.
        public static TableLayoutPanel GridStack(params Control[] controls)
        {
            // Unlike a flow stack (which uses the grid's default fixed height),
            // a percent-height table row expands with the available card/tab area.
            int gridCount = 0;
            // Process each control.
            foreach (Control control in controls)
                if (control is DataGridView)
                    gridCount++;

            if (gridCount == 0)
                throw new ArgumentException("GridStack requires a data grid.", "controls");

            TableLayoutPanel panel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = controls.Length,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                AutoSize = false,
                AutoScroll = true,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            panel.SuspendLayout();
            // Run the operation and handle any error.
            try
            {
                // Process the items in order.
                for (int i = 0; i < controls.Length; i++)
                {
                    Control control = controls[i];
                    DataGridView grid = control as DataGridView;
                    if (grid != null)
                    {
                        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / gridCount));
                        grid.Dock = DockStyle.Fill;
                        // Keep the header and two rows usable even when a narrow
                        // window causes the filter or footer rows to wrap.
                        grid.MinimumSize = new Size(grid.MinimumSize.Width,
                            Math.Max(grid.MinimumSize.Height, grid.ColumnHeadersHeight + 2 * grid.RowTemplate.Height));
                    }
                    else
                    {
                        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                        if (control is FlowLayoutPanel || control is TableLayoutPanel)
                            control.Dock = DockStyle.Fill;
                        else
                        {
                            // Preserve natural widths of labels and standalone buttons.
                            control.Dock = DockStyle.None;
                            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        }
                    }
                    panel.Controls.Add(control, 0, i);
                }
            }
            // Clean up after the operation.
            finally
            {
                panel.ResumeLayout(true);
            }
            return panel;
        }

        // Handle fit stack children.
        private static void FitStackChildren(FlowLayoutPanel panel)
        {
            int width = panel.ClientSize.Width - panel.Padding.Horizontal;
            if (width <= 0)
                return;
            // Process each child.
            foreach (Control child in panel.Controls)
            {
                if (child is DataGridView || child is System.Windows.Forms.DataVisualization.Charting.Chart ||
                    child is TableLayoutPanel)
                {
                    int target = Math.Max(1, width - child.Margin.Horizontal);
                    if (child.Width != target)
                        child.Width = target;
                }
            }
        }

        // Handle text box.
        public static TextBox TextBox(string text = "", int width = 220, bool multiline = false)
        {
            return new TextBox { Text = text, Width = width, Height = multiline ? 70 : 28, Multiline = multiline,
                BorderStyle = BorderStyle.FixedSingle, Font = Theme.Base, BackColor = Theme.Surface, ForeColor = Theme.Text, Margin = new Padding(3, 2, 10, 8) };
        }

        // Handle combo.
        public static ComboBox Combo(params string[] items)
        {
            ComboBox combo = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.Base, BackColor = Theme.Surface, ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat, Margin = new Padding(3, 2, 10, 8) };
            combo.Items.AddRange(items);
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
            return combo;
        }

        // Handle field.
        public static Control Field(string label, Control editor)
        {
            UiHelper.StyleEditor(editor);
            FlowLayoutPanel field = Stack(Label(label, true), editor);
            field.Width = Math.Max(editor.Width + 8, 210);
            field.Margin = new Padding(0, 0, 12, 6);
            return field;
        }

        // Handle grid.
        public static DataGridView Grid(string[] headers, params object[][] rows)
        {
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill, Margin = Padding.Empty };
            UiHelper.StyleGrid(grid);
            // Process each header.
            foreach (string header in headers)
                grid.Columns.Add(SafeName(header), header);
            // Process each row.
            foreach (object[] row in rows)
                grid.Rows.Add(row);
            // Handle the grid cell formatting event.
            grid.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e)
            {
                UiHelper.ColorStatus(e);
            };
            return grid;
        }

        // Handle card.
        public static CardPanel Card(string title, Control content, int height = 260)
        {
            CardPanel card = new CardPanel { Height = height, Margin = new Padding(0, 0, 0, 16) };
            Label titleLabel = Label(title, true);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 32;
            titleLabel.AutoSize = false;
            titleLabel.Font = Theme.CardTitle;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.UseMnemonic = false;
            // Handle the title label paint event.
            titleLabel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, titleLabel.Height - 1, titleLabel.Width, titleLabel.Height - 1);
            };
            content.Dock = DockStyle.Fill;
            FlowLayoutPanel flow = content as FlowLayoutPanel;
            if (flow != null)
            {
                flow.AutoSize = false;
                flow.AutoScroll = true;
                // Stack owns its fit events. Other flow layouts inside cards
                // can also contain grids and must fill the viewport.
                bool fitting = false;
                Action fit = delegate
                {
                    if (fitting || flow.Parent == null)
                        return;
                    fitting = true;
                    // Run the operation and handle any error.
                    try
                    {
                        FitStackChildren(flow);
                    }
                    // Clean up after the operation.
                    finally
                    {
                        fitting = false;
                    }
                };
                // Handle the flow size changed event.
                flow.SizeChanged += delegate
                {
                    fit();
                };
            }
            card.Controls.Add(content);
            card.Controls.Add(titleLabel);
            return card;
        }

        // Handle two columns.
        public static TableLayoutPanel TwoColumns(Control left, Control right, float leftPercent = 65F, int height = 330)
        {
            TableLayoutPanel table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Height = height,
                Margin = new Padding(0, 0, 0, 16), Padding = Padding.Empty };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F - leftPercent));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            left.Dock = DockStyle.Fill;
            right.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 8, 0);
            right.Margin = new Padding(8, 0, 0, 0);
            table.Controls.Add(left, 0, 0);
            table.Controls.Add(right, 1, 0);
            return table;
        }

        // Handle stats.
        public static FlowLayoutPanel Stats(params StatCard[] cards)
        {
            Control[] controls = new Control[cards.Length];
            // Process the items in order.
            for (int i = 0; i < cards.Length; i++)
                controls[i] = cards[i];
            FlowLayoutPanel panel = Row(controls);
            panel.Height = 108;
            panel.AutoSize = false;
            panel.WrapContents = false;
            panel.AutoScroll = true;
            Action fitCards = delegate
            {
                if (cards.Length == 0 || panel.ClientSize.Width < 1)
                    return;
                int available = panel.ClientSize.Width - panel.Padding.Horizontal;
                int each = Math.Max(152, (available - 12 * (cards.Length - 1)) / cards.Length);
                panel.SuspendLayout();
                // Run the operation and handle any error.
                try
                {
                    // Process the items in order.
                    for (int i = 0; i < cards.Length; i++)
                    {
                        cards[i].Width = each;
                        cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 12, 0);
                    }
                }
                // Clean up after the operation.
                finally
                {
                    panel.ResumeLayout();
                }
            };
            // Handle the panel size changed event.
            panel.SizeChanged += delegate
            {
                fitCards();
            };
            fitCards();
            return panel;
        }

        // Handle stat.
        public static StatCard Stat(string title, string value, string caption = "", Color? color = null)
        {
            return new StatCard { Title = title, Value = value, Caption = caption, ValueColor = color ?? Theme.Text };
        }

        // Handle safe name.
        public static string SafeName(string text)
        {
            string result = string.Empty;
            // Process each c.
            foreach (char c in text)
                if (char.IsLetterOrDigit(c))
                    result += c;
            return string.IsNullOrEmpty(result) ? "Column" : result;
        }
    }
}

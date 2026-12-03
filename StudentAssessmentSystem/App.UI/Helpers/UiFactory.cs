using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Controls;

namespace App.UI.Helpers
{
    public static class UiFactory
    {
        public static Label Label(string text, bool bold = false, Color? color = null)
        {
            return new Label { AutoSize = true, Text = text, Font = bold ? Theme.Bold : Theme.Base,
                ForeColor = color ?? Theme.Text, Margin = new Padding(3, 5, 8, 5) };
        }

        public static Button Button(string text, ButtonKind kind = ButtonKind.Secondary, EventHandler click = null)
        {
            Button button = new Button { Text = text, Margin = new Padding(0, 0, 8, 0) };
            UiHelper.StyleButton(button, kind);
            if (click != null) button.Click += click;
            else button.Click += delegate { MessageBox.Show(text + " completed (sample).", "Student Assessment System", MessageBoxButtons.OK, MessageBoxIcon.Information); };
            return button;
        }

        public static Button NavButton(string text, string formName, ButtonKind kind = ButtonKind.Secondary)
        {
            return Button(text, kind, delegate
            {
                if (Forms.MainForm.Current != null) Forms.MainForm.Current.ShowPage(formName);
            });
        }

        public static FlowLayoutPanel Row(params Control[] controls)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Margin = new Padding(0, 0, 0, 8) };
            panel.Controls.AddRange(controls);
            return panel;
        }

        public static FlowLayoutPanel Stack(params Control[] controls)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown, WrapContents = false, Dock = DockStyle.Fill, Margin = Padding.Empty };
            panel.Controls.AddRange(controls);
            foreach (Control control in panel.Controls)
                if (control is DataGridView || control is System.Windows.Forms.DataVisualization.Charting.Chart || control is TableLayoutPanel)
                    control.Dock = DockStyle.None;
            panel.SizeChanged += delegate
            {
                int width = System.Math.Max(180, panel.ClientSize.Width - 8);
                foreach (Control control in panel.Controls)
                    if (control is DataGridView || control is System.Windows.Forms.DataVisualization.Charting.Chart)
                        control.Width = width;
            };
            return panel;
        }

        public static TextBox TextBox(string text = "", int width = 220, bool multiline = false)
        {
            return new TextBox { Text = text, Width = width, Height = multiline ? 70 : 28, Multiline = multiline,
                BorderStyle = BorderStyle.FixedSingle, Font = Theme.Base, Margin = new Padding(3, 2, 10, 8) };
        }

        public static ComboBox Combo(params string[] items)
        {
            ComboBox combo = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.Base, Margin = new Padding(3, 2, 10, 8) };
            combo.Items.AddRange(items);
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
            return combo;
        }

        public static Control Field(string label, Control editor)
        {
            FlowLayoutPanel field = Stack(Label(label, true), editor);
            field.Width = Math.Max(editor.Width + 8, 210);
            field.Margin = new Padding(0, 0, 12, 6);
            return field;
        }

        public static DataGridView Grid(string[] headers, params object[][] rows)
        {
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill, Margin = Padding.Empty };
            UiHelper.StyleGrid(grid);
            foreach (string header in headers) grid.Columns.Add(SafeName(header), header);
            foreach (object[] row in rows) grid.Rows.Add(row);
            grid.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e) { UiHelper.ColorStatus(e); };
            return grid;
        }

        public static CardPanel Card(string title, Control content, int height = 260)
        {
            CardPanel card = new CardPanel { Height = height, Margin = new Padding(0, 0, 0, 16) };
            Label titleLabel = Label(title, true);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 28;
            titleLabel.AutoSize = false;
            content.Dock = DockStyle.Fill;
            FlowLayoutPanel flow = content as FlowLayoutPanel;
            if (flow != null)
            {
                flow.AutoSize = false;
                flow.AutoScroll = true;
                Action fitChildren = delegate
                {
                    int width = System.Math.Max(180, card.ClientSize.Width - card.Padding.Horizontal - 4);
                    flow.Width = width;
                    foreach (Control child in flow.Controls)
                        if (child is DataGridView || child is System.Windows.Forms.DataVisualization.Charting.Chart || child is TableLayoutPanel)
                            child.Width = width;
                };
                card.Resize += delegate { fitChildren(); };
                card.Layout += delegate { fitChildren(); };
            }
            card.Controls.Add(content);
            card.Controls.Add(titleLabel);
            return card;
        }

        public static TableLayoutPanel TwoColumns(Control left, Control right, float leftPercent = 65F, int height = 330)
        {
            TableLayoutPanel table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Height = height,
                Margin = new Padding(0, 0, 0, 16), Padding = Padding.Empty };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F - leftPercent));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            left.Dock = DockStyle.Fill; right.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 8, 0); right.Margin = new Padding(8, 0, 0, 0);
            table.Controls.Add(left, 0, 0); table.Controls.Add(right, 1, 0);
            return table;
        }

        public static FlowLayoutPanel Stats(params StatCard[] cards)
        {
            Control[] controls = new Control[cards.Length];
            for (int i = 0; i < cards.Length; i++) controls[i] = cards[i];
            FlowLayoutPanel panel = Row(controls);
            panel.Height = 108; panel.AutoSize = false; panel.WrapContents = false; panel.AutoScroll = true;
            return panel;
        }

        public static StatCard Stat(string title, string value, string caption = "", Color? color = null)
        {
            return new StatCard { Title = title, Value = value, Caption = caption, ValueColor = color ?? Theme.Text };
        }

        public static string SafeName(string text)
        {
            string result = string.Empty;
            foreach (char c in text) if (char.IsLetterOrDigit(c)) result += c;
            return string.IsNullOrEmpty(result) ? "Column" : result;
        }
    }
}

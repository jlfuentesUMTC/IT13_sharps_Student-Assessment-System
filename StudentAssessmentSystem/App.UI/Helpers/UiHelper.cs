using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;

namespace App.UI.Helpers
{
    // List the button kind values.
    public enum ButtonKind
    {
        Primary, Secondary, Danger
    }

    // List the pill kind values.
    public enum PillKind
    {
        Success, Danger, Warning, Info, Neutral
    }

    // Define ui helper.
    public static class UiHelper
    {
        // Style button.
        public static void StyleButton(Button button, ButtonKind kind)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.Font = Theme.Bold;
            button.Height = 34;
            button.AutoSize = true;
            button.Padding = new Padding(12, 0, 12, 0);
            button.FlatAppearance.BorderSize = 1;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.MouseOverBackColor = Theme.Subtle;
            button.FlatAppearance.MouseDownBackColor = Theme.PrimaryLight;
            switch (kind)
            {
                case ButtonKind.Primary:
                    button.BackColor = Theme.Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = Theme.Primary;
                    button.FlatAppearance.MouseOverBackColor = Theme.HeaderEnd;
                    button.FlatAppearance.MouseDownBackColor = Theme.PrimaryDark;
                    break;
                case ButtonKind.Danger:
                    button.BackColor = Color.White;
                    button.ForeColor = Theme.DangerText;
                    button.FlatAppearance.BorderColor = Theme.DangerText;
                    button.FlatAppearance.MouseOverBackColor = Theme.DangerBack;
                    button.FlatAppearance.MouseDownBackColor = Theme.DangerBack;
                    break;
                default:
                    button.BackColor = Color.White;
                    button.ForeColor = Theme.Text;
                    button.FlatAppearance.BorderColor = Theme.Border;
                    break;
            }
        }

        // Style grid.
        public static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(7, 2, 5, 2);
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Bold;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.Font = Theme.Base;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Background;
            grid.DefaultCellStyle.SelectionBackColor = Theme.PrimaryLight;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.DefaultCellStyle.Padding = new Padding(7, 2, 5, 2);
            grid.GridColor = Theme.Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 34;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Handle pill.
        public static void Pill(Label label, string text, PillKind kind)
        {
            label.AutoSize = true;
            label.Text = text;
            label.Font = Theme.Bold;
            label.Padding = new Padding(8, 3, 8, 3);
            switch (kind)
            {
                case PillKind.Success: label.BackColor = Theme.SuccessBack;
                    label.ForeColor = Theme.SuccessText;
                    break;
                case PillKind.Danger: label.BackColor = Theme.DangerBack;
                    label.ForeColor = Theme.DangerText;
                    break;
                case PillKind.Warning: label.BackColor = Theme.WarningBack;
                    label.ForeColor = Theme.WarningText;
                    break;
                case PillKind.Info: label.BackColor = Theme.PrimaryLight;
                    label.ForeColor = Theme.Primary;
                    break;
                default: label.BackColor = Theme.Background;
                    label.ForeColor = Theme.Muted;
                    break;
            }
        }

        // Presentation helpers only; no input values, events or enabled state are changed.
        public static GraphicsPath RoundedPath(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2F, Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0F)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Handle round button.
        public static void RoundButton(Button button)
        {
            Action round = delegate
            {
                if (button.Width < 2 || button.Height < 2)
                    return;
                using (GraphicsPath path = RoundedPath(new RectangleF(0, 0, button.Width, button.Height), 6F))
                    button.Region = new Region(path);
            };
            // Handle the button size changed event.
            button.SizeChanged += delegate
            {
                round();
            };
            round();
        }

        // Style editor.
        public static void StyleEditor(Control editor)
        {
            // Preserve native text editing, validation, selection and picker behavior.
            if (editor is TextBox)
            {
                TextBox text = (TextBox)editor;
                text.ForeColor = Theme.Text;
                text.BackColor = text.ReadOnly ? Theme.Background : Theme.Surface;
                text.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (editor is ComboBox)
            {
                ComboBox combo = (ComboBox)editor;
                combo.ForeColor = Theme.Text;
                combo.BackColor = Theme.Surface;
                combo.FlatStyle = FlatStyle.Flat;
            }
            else if (editor is NumericUpDown)
            {
                NumericUpDown number = (NumericUpDown)editor;
                number.ForeColor = Theme.Text;
                number.BackColor = Theme.Surface;
                number.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (editor is DateTimePicker)
            {
                DateTimePicker date = (DateTimePicker)editor;
                date.CalendarMonthBackground = Theme.Surface;
                date.CalendarForeColor = Theme.Text;
                date.CalendarTitleBackColor = Theme.Primary;
                date.CalendarTitleForeColor = Color.White;
            }
        }

        // Style chart.
        public static void StyleChart(Chart chart)
        {
            chart.BackColor = Theme.Surface;
            // Process each area.
            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = Theme.Surface;
                // Process each axis.
                foreach (Axis axis in new[] { area.AxisX, area.AxisY, area.AxisX2, area.AxisY2 })
                {
                    axis.LineColor = Theme.Border;
                    axis.MajorGrid.LineColor = Theme.Border;
                    axis.MinorGrid.LineColor = Theme.Border;
                    axis.MajorTickMark.LineColor = Theme.Border;
                    axis.MinorTickMark.LineColor = Theme.Border;
                    axis.LabelStyle.ForeColor = Theme.Muted;
                    axis.LabelStyle.Font = Theme.Small;
                    axis.TitleForeColor = Theme.Text;
                    axis.TitleFont = Theme.Bold;
                }
            }
            // Process each series.
            foreach (Series series in chart.Series)
            {
                series.LabelForeColor = Theme.Text;
                series.Font = Theme.Small;
            }
        }

        // Handle status color.
        public static Color? StatusColor(string value)
        {
            switch (value)
            {
                case "Active": case "Passed": case "Open": case "Easy": case "Current": case "Strength":
                case "Retain": case "Connected": case "Assigned": case "Submitted": case "Correct":
                case "Very Good": case "Good": return Theme.SuccessText;
                case "Scheduled": case "Upcoming": case "Average": case "In Progress": case "Proficient": return Theme.Primary;
                case "Marginal": case "Difficult": case "Revise": case "Low Sample": case "Auto-Submitted": return Theme.WarningText;
                case "Failed": case "Inactive": case "Poor": case "Discard": case "Missed": case "Needs Work":
                case "Incorrect": return Theme.DangerText;
                case "Draft": case "Closed": case "Ended": case "Not Started": case "Completed": return Theme.Muted;
                default: return null;
            }
        }

        // Handle color status.
        public static void ColorStatus(DataGridViewCellFormattingEventArgs e)
        {
            // Handle a missing value.
            if (e.Value == null)
                return;
            Color? color = StatusColor(Convert.ToString(e.Value));
            if (color.HasValue)
                e.CellStyle.ForeColor = color.Value;
        }
    }
}

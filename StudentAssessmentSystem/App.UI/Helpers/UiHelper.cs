using System;
using System.Drawing;
using System.Windows.Forms;

namespace App.UI.Helpers
{
    public enum ButtonKind { Primary, Secondary, Danger }
    public enum PillKind { Success, Danger, Warning, Info, Neutral }

    public static class UiHelper
    {
        public static void StyleButton(Button button, ButtonKind kind)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.Font = Theme.Bold;
            button.Height = 34;
            button.AutoSize = true;
            button.Padding = new Padding(12, 0, 12, 0);
            button.FlatAppearance.BorderSize = 1;
            switch (kind)
            {
                case ButtonKind.Primary:
                    button.BackColor = Theme.Primary; button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = Theme.Primary; break;
                case ButtonKind.Danger:
                    button.BackColor = Color.White; button.ForeColor = Theme.DangerText;
                    button.FlatAppearance.BorderColor = Theme.DangerText; break;
                default:
                    button.BackColor = Color.White; button.ForeColor = Theme.Text;
                    button.FlatAppearance.BorderColor = Theme.Border; break;
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Bold;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.SelectionBackColor = Theme.PrimaryLight;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.DefaultCellStyle.Padding = new Padding(4);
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

        public static void Pill(Label label, string text, PillKind kind)
        {
            label.AutoSize = true;
            label.Text = text;
            label.Font = Theme.Bold;
            label.Padding = new Padding(6, 2, 6, 2);
            switch (kind)
            {
                case PillKind.Success: label.BackColor = Theme.SuccessBack; label.ForeColor = Theme.SuccessText; break;
                case PillKind.Danger: label.BackColor = Theme.DangerBack; label.ForeColor = Theme.DangerText; break;
                case PillKind.Warning: label.BackColor = Theme.WarningBack; label.ForeColor = Theme.WarningText; break;
                case PillKind.Info: label.BackColor = Theme.PrimaryLight; label.ForeColor = Theme.Primary; break;
                default: label.BackColor = Theme.Background; label.ForeColor = Theme.Muted; break;
            }
        }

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

        public static void ColorStatus(DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            Color? color = StatusColor(Convert.ToString(e.Value));
            if (color.HasValue) e.CellStyle.ForeColor = color.Value;
        }
    }
}

using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class ItemAnalysisViewerForm : PageForm
    {
        private readonly Panel lowSamplePanel = new Panel();
        private readonly Label responseLabel = new Label();
        private readonly DataGridView itemsGrid;

        public ItemAnalysisViewerForm()
        {
            SetHeader("Item Analysis Viewer", "Difficulty Index (P), Discrimination Index (D), and Distractor Effectiveness",
                UiFactory.NavButton("Export Report", "ReportViewerForm"));
            ComboBox section = UiFactory.Combo("All Sections (100 responses)", "BSIT 1-A (42 responses)", "BSIT 1-B (24 responses)");
            responseLabel.AutoSize = true; responseLabel.Font = Theme.Bold; responseLabel.Margin = new Padding(8);
            section.SelectedIndexChanged += delegate { LoadItems(section.SelectedIndex == 2 ? 24 : section.SelectedIndex == 1 ? 42 : 100); };
            AddBody(UiFactory.Card("Analysis Filters", UiFactory.Row(UiFactory.Combo("Midterm Exam - Control Structures"), section,
                responseLabel, UiFactory.Label("Top and bottom 27% (27 students each)", false, Theme.Muted)), 100));

            lowSamplePanel.Height = 58; lowSamplePanel.BackColor = Theme.WarningBack; lowSamplePanel.Padding = new Padding(12);
            Label warning = UiFactory.Label("Only 24 responses. Item analysis needs at least 30 responses for reliable results.", true, Theme.WarningText);
            warning.Dock = DockStyle.Left;
            Button switchButton = UiFactory.Button("Switch to All Sections", ButtonKind.Secondary, delegate { section.SelectedIndex = 0; });
            switchButton.Dock = DockStyle.Right; lowSamplePanel.Controls.Add(switchButton); lowSamplePanel.Controls.Add(warning); AddBody(lowSamplePanel);

            AddBody(UiFactory.Stats(UiFactory.Stat("Easy (P > 0.75)", "9"), UiFactory.Stat("Average (0.25-0.75)", "24"),
                UiFactory.Stat("Difficult (P < 0.25)", "7"), UiFactory.Stat("Flagged (D < 0.30)", "4", "Review required", Theme.DangerText)));
            itemsGrid = UiFactory.Grid(new[] { "Item", "P", "Level", "D", "Interpretation", "Flag" },
                new object[] { "Item 1", "0.82", "Easy", "0.333", "Good", "-" },
                new object[] { "Item 2", "0.64", "Average", "0.481", "Very Good", "-" },
                new object[] { "Item 5", "0.70", "Average", "0.259", "Marginal - revise", "Revise" },
                new object[] { "Item 8", "0.55", "Average", "0.444", "Very Good", "-" },
                new object[] { "Item 12", "0.18", "Difficult", "0.080", "Poor - discard", "Discard" },
                new object[] { "Item 19", "0.86", "Easy", "0.140", "Poor - discard", "Discard" });
            itemsGrid.RowPrePaint += delegate(object sender, DataGridViewRowPrePaintEventArgs e)
            {
                string flag = System.Convert.ToString(itemsGrid.Rows[e.RowIndex].Cells[5].Value);
                if (flag == "Revise") itemsGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Theme.WarningBack;
                if (flag == "Discard") itemsGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Theme.DangerBack;
            };
            AddBody(UiFactory.Card("Item Statistics (40 Items)", itemsGrid, 340));

            Chart chart = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            chart.ChartAreas.Add(new ChartArea("Choices"));
            Series series = new Series("Responses") { ChartType = SeriesChartType.Bar, Color = Theme.Primary };
            series.Points.AddXY("A", 15); series.Points.AddXY("B (Correct)", 70); series.Points.AddXY("C", 10); series.Points.AddXY("D", 5); chart.Series.Add(series);
            DataGridView choices = UiFactory.Grid(new[] { "Choice", "Total", "Upper (27)", "Lower (27)" },
                new object[] { "A", 15, 8, 7 }, new object[] { "B (Correct)", 70, 25, 18 },
                new object[] { "C", 10, 1, 3 }, new object[] { "D", 5, 0, 2 });
            SplitContainer distractor = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 130 };
            distractor.Panel1.Controls.Add(chart); distractor.Panel2.Controls.Add(choices);
            Control rules = UiFactory.Stack(UiFactory.Label("Difficulty Index (P = Correct / Total)", true),
                UiFactory.Label("P > 0.75 Easy\n0.25-0.75 Average\nP < 0.25 Difficult"),
                UiFactory.Label("Discrimination Index (D = Upper 27% - Lower 27%)", true),
                UiFactory.Label("D >= 0.40 Very Good\n0.30-0.39 Good\n0.20-0.29 Marginal (Revise)\nD < 0.20 Poor (Discard)"));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Distractor Analysis - Item 5", distractor), UiFactory.Card("Interpretation Rules", rules), 65F, 370));
            LoadItems(100);
        }

        private void LoadItems(int responses)
        {
            responseLabel.Text = responses + " responses";
            lowSamplePanel.Visible = responses < 30;
        }
    }
}

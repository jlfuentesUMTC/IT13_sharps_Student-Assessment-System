using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class ClassPerformanceForm : PageForm
    {
        public ClassPerformanceForm()
        {
            SetHeader("Class Performance Analytics", "Score distribution, percentiles, and intervention targets for BSIT 1-A",
                UiFactory.Combo("Midterm Exam"), UiFactory.Combo("BSIT 1-A", "BSIT 1-B", "BSIT 1-C"));
            AddBody(UiFactory.Stats(UiFactory.Stat("Mean", "78.4"), UiFactory.Stat("Median", "80"), UiFactory.Stat("Mode", "82"),
                UiFactory.Stat("Standard Deviation", "9.6", "Score spread across 42 students")));
            Chart histogram = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            histogram.ChartAreas.Add(new ChartArea("Distribution"));
            Series bars = new Series("Students") { ChartType = SeriesChartType.Column, Color = Theme.Primary };
            string[] bins = { "<50", "50-59", "60-69", "70-74", "75-79", "80-84", "85-89", "90-100" };
            int[] counts = { 2, 3, 4, 3, 8, 12, 6, 4 };
            for (int i = 0; i < bins.Length; i++) { int p = bars.Points.AddXY(bins[i], counts[i]); bars.Points[p].Color = i < 4 ? Theme.DangerText : i < 7 ? Theme.Primary : Theme.SuccessText; }
            histogram.Series.Add(bars);
            DataGridView percentiles = UiFactory.Grid(new[] { "Percentile", "Score", "Grade" },
                new object[] { "90th", "90%", "A" }, new object[] { "75th", "84%", "C" },
                new object[] { "50th (Median)", "80%", "C" }, new object[] { "25th", "72%", "F" }, new object[] { "10th", "62%", "F" });
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Score Distribution (Passing Threshold: 75% - N = 42)", histogram),
                UiFactory.Card("Percentile Ranks", percentiles), 62F, 330));
            DataGridView top = UiFactory.Grid(new[] { "Rank", "Student Name", "Score" },
                new object[] { 1, "Alvarez, Clarisse Mae", "96% (48/50)" }, new object[] { 2, "Bautista, Kevin Lloyd", "92% (46/50)" },
                new object[] { 3, "Lim, Samantha Grace", "92% (46/50)" }, new object[] { 4, "Ocampo, Daniel", "90% (45/50)" },
                new object[] { 5, "Delos Reyes, Patricia", "88% (44/50)" });
            DataGridView intervention = UiFactory.Grid(new[] { "Student Name", "Weakest Topic", "Score" },
                new object[] { "Villanueva, Mark", "Nested Loops", "48%" }, new object[] { "Ramos, Carlo", "Switch Statements", "62%" },
                new object[] { "Castillo, Joshua", "Loop Termination", "64%" }, new object[] { "Navarro, Janine", "Boolean Expressions", "70%" },
                new object[] { "Aquino, Bryan", "Control Structures", "72%" });
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Top Performers (Top 5)", top), UiFactory.Card("Students Needing Intervention (12 Students)", intervention), 50F, 300));
            DataGridView difficult = UiFactory.Grid(new[] { "Item", "Topic", "Correct % (P)" },
                new object[] { "Item 12", "Nested for-loop trace", "18% (0.18)" }, new object[] { "Item 28", "do-while post-condition", "21% (0.21)" },
                new object[] { "Item 34", "Compound if-else logic", "24% (0.24)" });
            DataGridView easy = UiFactory.Grid(new[] { "Item", "Topic", "Correct % (P)" },
                new object[] { "Item 3", "if-statement syntax", "95% (0.95)" }, new object[] { "Item 7", "break keyword usage", "91% (0.91)" },
                new object[] { "Item 19", "switch default case", "86% (0.86)" });
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Most Difficult Questions", difficult), UiFactory.Card("Least Difficult Questions", easy), 50F, 250));
        }
    }
}

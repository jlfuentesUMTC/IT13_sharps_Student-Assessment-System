using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class SystemConfigurationForm : PageForm
    {
        public SystemConfigurationForm()
        {
            SetHeader("Global Assessment Rules", "Configure grading scale ranges, default passing score, and item analysis thresholds.");
            TabControl tabs = new TabControl { Dock = DockStyle.Fill };
            TabPage grading = new TabPage("Grading Scale");
            DataGridView scale = UiFactory.Grid(new[] { "Letter", "Min %", "Max %" }, new object[] { "A", 90, 100 }, new object[] { "B", 85, 89 },
                new object[] { "C", 80, 84 }, new object[] { "D", 75, 79 }, new object[] { "F", 0, 74 }); scale.ReadOnly = false;
            grading.Controls.Add(UiFactory.Stack(scale, UiFactory.Row(UiFactory.Button("Add Row"), UiFactory.Button("Remove Row", ButtonKind.Danger),
                UiFactory.Button("Reset to Default"), UiFactory.Button("Save Changes", ButtonKind.Primary))));
            TabPage passing = new TabPage("Passing Score");
            passing.Controls.Add(UiFactory.Stack(UiFactory.Label("Default passing score (%)", true), new NumericUpDown { Minimum = 1, Maximum = 100, Value = 75, Width = 140 }, UiFactory.Button("Save", ButtonKind.Primary)));
            TabPage analysis = new TabPage("Item Analysis");
            analysis.Controls.Add(UiFactory.Stack(UiFactory.Row(UiFactory.Field("Upper/lower group (%)", Number(27, 100, 0)), UiFactory.Field("Minimum responses", Number(30, 500, 1))),
                UiFactory.Row(UiFactory.Field("Easy cutoff", DecimalNumber(0.75M)), UiFactory.Field("Difficult cutoff", DecimalNumber(0.25M))),
                UiFactory.Row(UiFactory.Field("Very Good D", DecimalNumber(0.40M)), UiFactory.Field("Good D", DecimalNumber(0.30M)), UiFactory.Field("Marginal D", DecimalNumber(0.20M))),
                UiFactory.Button("Save", ButtonKind.Primary)));
            tabs.TabPages.Add(grading); tabs.TabPages.Add(passing); tabs.TabPages.Add(analysis);
            AddBody(UiFactory.Card("Configuration", tabs, 500));
        }

        private NumericUpDown Number(decimal value, decimal maximum, decimal minimum) { return new NumericUpDown { Value = value, Maximum = maximum, Minimum = minimum, Width = 140 }; }
        private NumericUpDown DecimalNumber(decimal value) { return new NumericUpDown { DecimalPlaces = 2, Increment = 0.05M, Minimum = 0, Maximum = 1, Value = value, Width = 140 }; }
    }
}

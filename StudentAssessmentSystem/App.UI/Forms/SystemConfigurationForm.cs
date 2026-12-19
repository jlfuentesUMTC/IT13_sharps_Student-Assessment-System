using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the system configuration screen.
    public class SystemConfigurationForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView scale = UiFactory.Grid(new[] { "Letter", "Min %", "Max %" });
        private readonly NumericUpDown passing = Number(75, 100, 1);
        private readonly NumericUpDown group = DecimalNumber(0.27M);
        private readonly NumericUpDown responses = Number(30, 500, 1);
        private readonly NumericUpDown easy = DecimalNumber(0.75M);
        private readonly NumericUpDown difficult = DecimalNumber(0.25M);
        private readonly NumericUpDown veryGood = DecimalNumber(0.40M);
        private readonly NumericUpDown good = DecimalNumber(0.30M);
        private readonly NumericUpDown marginal = DecimalNumber(0.20M);

        // Set up the system configuration.
        public SystemConfigurationForm()
        {
            SetHeader("Global Assessment Rules", "Configure grading scale ranges, default passing score, and item analysis thresholds.");
            scale.ReadOnly = false;
            scale.AllowUserToAddRows = false;
            scale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };
            TabPage grading = new TabPage("Grading Scale");
            grading.Controls.Add(UiFactory.GridStack(scale, UiFactory.Row(
                UiFactory.Button("Add Row", ButtonKind.Secondary, delegate
                {
                    scale.Rows.Add("", 0, 0);
                }),
                UiFactory.Button("Remove Row", ButtonKind.Danger, delegate
                {
                    RemoveScaleRow();
                }),
                UiFactory.Button("Reset to Default", ButtonKind.Secondary, delegate
                {
                    LoadDefaultScale();
                }),
                UiFactory.Button("Save Changes", ButtonKind.Primary, delegate
                {
                    SaveScale();
                }))));

            TabPage passingTab = new TabPage("Passing Score");
            passingTab.Controls.Add(UiFactory.Stack(
                UiFactory.Label("Default passing score (%)", true), passing,
                UiFactory.Button("Save", ButtonKind.Primary, delegate
                {
                    SaveSettings();
                })));

            TabPage analysis = new TabPage("Item Analysis");
            analysis.Controls.Add(UiFactory.Stack(
                UiFactory.Row(UiFactory.Field("Upper/lower group (fraction)", group), UiFactory.Field("Minimum responses", responses)),
                UiFactory.Row(UiFactory.Field("Easy cutoff", easy), UiFactory.Field("Difficult cutoff", difficult)),
                UiFactory.Row(UiFactory.Field("Very Good D", veryGood), UiFactory.Field("Good D", good), UiFactory.Field("Marginal D", marginal)),
                UiFactory.Button("Save", ButtonKind.Primary, delegate
                {
                    SaveSettings();
                })));

            tabs.TabPages.Add(grading);
            tabs.TabPages.Add(passingTab);
            tabs.TabPages.Add(analysis);
            AddBody(UiFactory.Card("Configuration", tabs, 520));
            // Handle the load event.
            Load += delegate
            {
                LoadConfiguration();
            };
        }

        // Load configuration.
        private void LoadConfiguration()
        {
            // Run the operation and handle any error.
            try
            {
                List<GradeScaleRecord> ranges = AppServices.Configuration.GetGradeScale();
                // Handle an empty list.
                if (ranges.Count == 0)
                    LoadDefaultScale();
                else
                {
                    scale.Rows.Clear();
                    // Process each range.
                    foreach (GradeScaleRecord range in ranges)
                        scale.Rows.Add(range.Letter, range.MinPercent.ToString("0.##"), range.MaxPercent.ToString("0.##"));
                }
                AssessmentRuleSettings settings = AppServices.Configuration.GetSettings();
                passing.Value = Clamp(settings.PassingScore, passing);
                group.Value = Clamp(settings.GroupFraction, group);
                responses.Value = Clamp(settings.MinResponses, responses);
                easy.Value = Clamp(settings.EasyAbove, easy);
                difficult.Value = Clamp(settings.DifficultBelow, difficult);
                veryGood.Value = Clamp(settings.VeryGoodFrom, veryGood);
                good.Value = Clamp(settings.GoodFrom, good);
                marginal.Value = Clamp(settings.MarginalFrom, marginal);
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load assessment rules.\n\n" + ex.Message);
            }
        }

        // Load default scale.
        private void LoadDefaultScale()
        {
            scale.Rows.Clear();
            scale.Rows.Add("A", 90, 100);
            scale.Rows.Add("B", 85, 89.99);
            scale.Rows.Add("C", 80, 84.99);
            scale.Rows.Add("D", 75, 79.99);
            scale.Rows.Add("F", 0, 74.99);
        }

        // Remove scale row.
        private void RemoveScaleRow()
        {
            if (scale.CurrentRow != null && !scale.CurrentRow.IsNewRow)
                scale.Rows.Remove(scale.CurrentRow);
        }

        // Save scale.
        private void SaveScale()
        {
            // Run the operation and handle any error.
            try
            {
                var ranges = new List<GradeScaleRecord>();
                // Process each row.
                foreach (DataGridViewRow row in scale.Rows)
                {
                    if (row.IsNewRow)
                        continue;
                    ranges.Add(new GradeScaleRecord
                    {
                        Letter = Convert.ToString(row.Cells[0].Value).Trim(),
                        MinPercent = Convert.ToDouble(row.Cells[1].Value),
                        MaxPercent = Convert.ToDouble(row.Cells[2].Value)
                    });
                }
                AppServices.Configuration.SaveGradeScale(ranges);
                LoadConfiguration();
                ShowInfo("Grading scale saved successfully.");
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save the grading scale.\n\n" + ex.Message);
            }
        }

        // Save settings.
        private void SaveSettings()
        {
            // Run the operation and handle any error.
            try
            {
                AppServices.Configuration.SaveSettings(new AssessmentRuleSettings
                {
                    PassingScore = Convert.ToDouble(passing.Value),
                    GroupFraction = Convert.ToDouble(group.Value),
                    MinResponses = Convert.ToInt32(responses.Value),
                    EasyAbove = Convert.ToDouble(easy.Value),
                    DifficultBelow = Convert.ToDouble(difficult.Value),
                    VeryGoodFrom = Convert.ToDouble(veryGood.Value),
                    GoodFrom = Convert.ToDouble(good.Value),
                    MarginalFrom = Convert.ToDouble(marginal.Value)
                });
                ShowInfo("Assessment rules saved successfully.");
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save assessment rules.\n\n" + ex.Message);
            }
        }

        // Handle number.
        private static NumericUpDown Number(decimal value, decimal maximum, decimal minimum)
        {
            return new NumericUpDown { Value = value, Maximum = maximum, Minimum = minimum, Width = 140 };
        }

        // Handle decimal number.
        private static NumericUpDown DecimalNumber(decimal value)
        {
            return new NumericUpDown { DecimalPlaces = 2, Increment = 0.01M, Minimum = 0, Maximum = 1, Value = value, Width = 140 };
        }

        // Handle clamp.
        private static decimal Clamp(double value, NumericUpDown editor)
        {
            decimal converted = Convert.ToDecimal(value);
            return Math.Max(editor.Minimum, Math.Min(editor.Maximum, converted));
        }
    }
}

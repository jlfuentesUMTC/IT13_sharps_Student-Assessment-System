
using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.BLL.Strategies;
using App.DAL.Interfaces;
using App.Models.Results;

namespace App.BLL.Managers
{
    public class ClassPerformanceManager
    {
        private readonly IAttemptRepository attempts;

        private readonly ClassStatistics stats =
            new ClassStatistics();

        public ClassPerformanceManager(
            IAttemptRepository attempts)
        {
            this.attempts = attempts;
        }

        public List<TestResult> GetResults(
            int testId,
            int? sectionId)
        {
            return attempts.GetResults(testId, sectionId);
        }

        public ClassPerformanceView Load(
            int testId,
            int? sectionId,
            double passingPercent = 75)
        {
            List<TestResult> results =
                attempts.GetResults(testId, sectionId);

            List<double> pct = results
                .Select(r => r.Percentage)
                .ToList();

            GradeScale scale = GradeScale.Default();

            var view = new ClassPerformanceView
            {
                StudentCount = results.Count,
                Mean = stats.Mean(pct),
                Median = stats.Median(pct),
                Modes = stats.Mode(pct),
                StandardDeviation =
                    stats.StandardDeviation(pct),

                Histogram = stats.Histogram(pct),

                TopPerformers = results
                    .OrderByDescending(r => r.Percentage)
                    .Take(5)
                    .ToList(),

                NeedIntervention = results
                    .Where(r => r.Percentage < passingPercent)
                    .OrderBy(r => r.Percentage)
                    .ToList()
            };

            foreach (double p in new[]
            {
                90.0, 75.0, 50.0, 25.0, 10.0
            })
            {
                double score = stats.PercentileValue(pct, p);

                view.Percentiles.Add(new PercentileRow
                {
                    Label = p + "th Percentile" +
                        (p == 50 ? " (Median)" : ""),

                    Score = score,
                    Grade = scale.LetterFor(score)
                });
            }

            return view;
        }
    }
}

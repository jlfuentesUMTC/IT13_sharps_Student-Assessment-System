using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.BLL.Strategies;
using App.DAL.Interfaces;
using App.Models.Results;

namespace App.BLL.Managers
{
    // Manage class performance operations.
    public class ClassPerformanceManager
    {
        // Keep the required values and services.
        private readonly IAttemptRepository attempts;
        private readonly IQuestionRepository questions;
        private readonly AssessmentConfigurationManager configuration;

        private readonly ClassStatistics stats =
            new ClassStatistics();

        // Set up the class performance manager.
        public ClassPerformanceManager(
            IAttemptRepository attempts,
            IQuestionRepository questions = null,
            AssessmentConfigurationManager configuration = null)
        {
            this.attempts = attempts;
            this.questions = questions;
            this.configuration = configuration;
        }

        // Get results.
        public List<TestResult> GetResults(
            int testId,
            int? sectionId)
        {
            return attempts.GetResults(testId, sectionId);
        }

        // Load the data.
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

            GradeScale scale = configuration == null ? GradeScale.Default() : configuration.BuildGradeScale();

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

            // Process each p.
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

            if (questions != null && results.Count > 0)
                PopulateTopics(view, testId, sectionId);

            return view;
        }

        // Handle populate topics.
        private void PopulateTopics(ClassPerformanceView view,
            int testId, int? sectionId)
        {
            var items = questions.GetByTest(testId);
            // Process each q.
            foreach (var q in items)
                view.QuestionTopics[q.QuestionId] = q.TopicName;

            if (view.NeedIntervention.Count == 0)
                return;

            var responses = attempts.GetResponses(testId, sectionId)
                .ToLookup(r => r.StudentId);
            var topics = items.Where(q => q.Points > 0 &&
                !string.IsNullOrWhiteSpace(q.TopicName))
                .GroupBy(q => new { q.SubjectId, q.TopicId }).ToList();

            // Process each student.
            foreach (var student in view.NeedIntervention)
            {
                var answers = responses[student.StudentId].ToList();
                // Do not mix multiple attempts or incomplete response sets.
                if (answers.Count != items.Count ||
                    answers.Select(a => a.QuestionId).Distinct().Count() != items.Count)
                    continue;

                var byQuestion = answers.ToDictionary(a => a.QuestionId);
                if (items.Any(q => !byQuestion.ContainsKey(q.QuestionId)))
                    continue;

                var weakest = topics.Select(t => new
                {
                    Name = t.First().TopicName,
                    Ratio = t.Sum(q => byQuestion[q.QuestionId].PointsEarned)
                    / t.Sum(q => q.Points)
                }).OrderBy(t => t.Ratio).ThenBy(t => t.Name).FirstOrDefault();

                if (weakest != null)
                    view.WeakestTopics[student.StudentId] = weakest.Name;
            }
        }
    }
}

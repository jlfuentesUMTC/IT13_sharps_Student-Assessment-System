using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.DAL.Interfaces;
using App.Models.Results;
using App.Models.Tests;

namespace App.BLL.Managers
{
    // Manage item analysis operations.
    public class ItemAnalysisManager
    {
        // Keep the required values and services.
        private readonly IAttemptRepository attempts;
        private readonly IQuestionRepository questions;
        private readonly AssessmentConfigurationManager configuration;

        // Set up the item analysis manager.
        public ItemAnalysisManager(
            IAttemptRepository attempts,
            IQuestionRepository questions,
            AssessmentConfigurationManager configuration = null)
        {
            this.attempts = attempts;
            this.questions = questions;
            this.configuration = configuration;
        }

        // Calculate difficulty and discrimination for each question.
        public ItemAnalysisResult Analyze(
            int testId,
            int? sectionId)
        {
            ItemAnalysisResult result = CreateAnalyzer().Analyze(
                attempts.GetResponses(testId, sectionId));

            List<MultipleChoiceQuestion> order =
                questions.GetByTest(testId);

            // Process each s.
            foreach (ItemStatistic s in result.Items)
            {
                s.ItemNumber = order.FindIndex(
                    q => q.QuestionId == s.QuestionId) + 1;
            }

            result.Items.Sort(
                (a, b) => a.ItemNumber.CompareTo(b.ItemNumber));

            return result;
        }

        // Count responses for each answer choice.
        public List<ChoiceStatistic> AnalyzeChoices(
            int testId,
            int? sectionId,
            int questionId)
        {
            List<ItemResponse> responses =
                attempts.GetResponses(testId, sectionId);

            MultipleChoiceQuestion q = questions
                .GetByTest(testId)
                .First(x => x.QuestionId == questionId);

            List<int> ids = q.Choices
                .OrderBy(c => c.DisplayOrder)
                .Select(c => c.ChoiceId)
                .ToList();

            List<ChoiceStatistic> stats =
                CreateAnalyzer().AnalyzeChoices(
                responses,
                questionId,
                ids,
                q.CorrectChoice.ChoiceId);

            // Process the items in order.
            for (int i = 0; i < stats.Count; i++)
            {
                stats[i].Letter =
                    ((char)('A' + i)).ToString();
            }

            return stats;
        }

        // Create analyzer.
        private ItemAnalyzer CreateAnalyzer()
        {
            return configuration == null ? new ItemAnalyzer() : new ItemAnalyzer(configuration.BuildAnalysisSettings());
        }
    }
}

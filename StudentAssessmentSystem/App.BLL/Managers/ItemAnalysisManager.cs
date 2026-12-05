
using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.DAL.Interfaces;
using App.Models.Results;
using App.Models.Tests;

namespace App.BLL.Managers
{
    public class ItemAnalysisManager
    {
        private readonly IAttemptRepository attempts;
        private readonly IQuestionRepository questions;

        private readonly ItemAnalyzer analyzer =
            new ItemAnalyzer();

        public ItemAnalysisManager(
            IAttemptRepository attempts,
            IQuestionRepository questions)
        {
            this.attempts = attempts;
            this.questions = questions;
        }

        public ItemAnalysisResult Analyze(
            int testId,
            int? sectionId)
        {
            ItemAnalysisResult result = analyzer.Analyze(
                attempts.GetResponses(testId, sectionId));

            List<MultipleChoiceQuestion> order =
                questions.GetByTest(testId);

            foreach (ItemStatistic s in result.Items)
            {
                s.ItemNumber = order.FindIndex(
                    q => q.QuestionId == s.QuestionId) + 1;
            }

            result.Items.Sort(
                (a, b) => a.ItemNumber.CompareTo(b.ItemNumber));

            return result;
        }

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
                analyzer.AnalyzeChoices(
                    responses,
                    questionId,
                    ids,
                    q.CorrectChoice.ChoiceId);

            for (int i = 0; i < stats.Count; i++)
            {
                stats[i].Letter =
                    ((char)('A' + i)).ToString();
            }

            return stats;
        }
    }
}

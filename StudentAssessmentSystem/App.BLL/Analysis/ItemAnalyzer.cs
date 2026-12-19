using System.Collections.Generic;
using System.Linq;
using App.Models.Results;

namespace App.BLL.Analysis
{
    // Define item analyzer.
    public class ItemAnalyzer
    {
        // Keep the required values and services.
        private readonly AnalysisSettings settings;
        private readonly DifficultyCalculator difficulty;
        private readonly DiscriminationCalculator discrimination;

        // Set up the item analyzer.
        public ItemAnalyzer() : this(new AnalysisSettings())
        {
        }

        // Set up the item analyzer.
        public ItemAnalyzer(AnalysisSettings settings)
        {
            this.settings = settings;
            difficulty = new DifficultyCalculator(settings);
            discrimination = new DiscriminationCalculator(settings);
        }

        // Define groups.
        private class Groups
        {
            // Keep the required values and services.
            public int StudentCount;
            public int Size;

            public HashSet<int> Upper = new HashSet<int>();
            public HashSet<int> Lower = new HashSet<int>();
        }

        // Rank students and form the upper and lower groups.
        private Groups BuildGroups(List<ItemResponse> all)
        {
            // Rank students by their total score.
            List<int> ranked = all.GroupBy(r => r.StudentId)
                .Select(g => new
                {
                    StudentId = g.Key,
                    Score = g.Sum(r => r.PointsEarned)
                })
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.StudentId)
                .Select(s => s.StudentId)
                .ToList();

            // Choose the upper and lower score groups.
            var groups = new Groups();

            groups.StudentCount = ranked.Count;
            groups.Size = discrimination.GroupSize(ranked.Count);

            groups.Upper = new HashSet<int>(
                ranked.Take(groups.Size));

            groups.Lower = new HashSet<int>(
                ranked.Skip(ranked.Count - groups.Size));

            return groups;
        }

        // Calculate difficulty and discrimination for each question.
        public ItemAnalysisResult Analyze(
            IEnumerable<ItemResponse> responses)
        {
            List<ItemResponse> all = responses.ToList();

            var result = new ItemAnalysisResult();

            // Handle an empty list.
            if (all.Count == 0)
                return result;

            // Build the score groups for analysis.
            Groups g = BuildGroups(all);

            result.StudentCount = g.StudentCount;
            result.GroupSize = g.Size;
            result.IsReliable =
                g.StudentCount >= settings.MinResponses;

            var byItem = all.GroupBy(r => r.QuestionId)
                .OrderBy(x => x.Key);

            // Process each item.
            foreach (IGrouping<int, ItemResponse> item in byItem)
            {
                int total = item.Count();

                // Count correct responses for the item.
                int correct = item.Count(r => r.IsCorrect);

                int upperCorrect = item.Count(r =>
                    r.IsCorrect &&
                    g.Upper.Contains(r.StudentId));

                int lowerCorrect = item.Count(r =>
                    r.IsCorrect &&
                    g.Lower.Contains(r.StudentId));

                // Calculate the difficulty and discrimination values.
                double p = difficulty.Calculate(correct, total);

                double d = discrimination.Calculate(
                    upperCorrect,
                    lowerCorrect,
                    g.Size);

                result.Items.Add(new ItemStatistic
                {
                    QuestionId = item.Key,
                    Responses = total,
                    CorrectCount = correct,
                    Difficulty = p,
                    DifficultyLevel = difficulty.Interpret(p),
                    Discrimination = d,
                    Interpretation = discrimination.Interpret(d),
                    Flag = discrimination.Flag(d),
                    UpperCorrect = upperCorrect,
                    LowerCorrect = lowerCorrect
                });
            }

            return result;
        }

        // Count responses for each answer choice.
        public List<ChoiceStatistic> AnalyzeChoices(
            IEnumerable<ItemResponse> responses,
            int questionId,
            IList<int> choiceIds,
            int correctChoiceId)
        {
            List<ItemResponse> all = responses.ToList();

            // Build the score groups for analysis.
            Groups g = BuildGroups(all);

            List<ItemResponse> forItem = all
                .Where(r => r.QuestionId == questionId)
                .ToList();

            return choiceIds.Select(id => new ChoiceStatistic
            {
                ChoiceId = id,

                IsCorrect = id == correctChoiceId,

                Total = forItem.Count(r =>
                    r.ChoiceId == id),

                Upper = forItem.Count(r =>
                    r.ChoiceId == id &&
                    g.Upper.Contains(r.StudentId)),

                Lower = forItem.Count(r =>
                    r.ChoiceId == id &&
                    g.Lower.Contains(r.StudentId))

            }).ToList();
        }
    }
}

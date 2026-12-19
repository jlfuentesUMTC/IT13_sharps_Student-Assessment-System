using System.Collections.Generic;
using System.Linq;
using App.BLL.Analysis;
using App.BLL.Managers;
using App.BLL.Strategies;
using App.Models.Results;
using App.Models.Tests;
using NUnit.Framework;

namespace App.Tests
{
    [TestFixture]
    // Define statistics tests.
    public class StatisticsTests
    {
        // Handle ladder.
        private static List<ItemResponse> Ladder(int students)
        {
            var list = new List<ItemResponse>();

            // Process the items in order.
            for (int s = 1; s <= students; s++)
            {
                // Process the items in order.
                for (int j = 1; j <= 30; j++)
                {
                    bool ok = s - 1 >= j;

                    list.Add(new ItemResponse
                    {
                        StudentId = s,
                        QuestionId = j,
                        IsCorrect = ok,
                        ChoiceId = j * 10 + (ok ? 1 : 2),
                        PointsEarned = ok ? 1 : 0
                    });
                }
            }

            return list;
        }

        // Handle item.
        private static ItemStatistic Item(
            ItemAnalysisResult r, int id)
        {
            return r.Items.Single(i => i.QuestionId == id);
        }

        // ========================================
        // DIFFICULTY TESTS
        // ========================================

        [Test]
        // Verify difficulty project document example.
        public void Difficulty_ProjectDocumentExample()
        {
            var calc = new DifficultyCalculator();

            Assert.That(calc.Calculate(70, 100),
                Is.EqualTo(0.70).Within(0.0001));

            Assert.That(calc.Interpret(0.70),
                Is.EqualTo("Average"));
        }

        [Test]
        // Verify difficulty levels and boundaries.
        public void Difficulty_LevelsAndBoundaries()
        {
            var calc = new DifficultyCalculator();

            Assert.That(calc.Interpret(0.76),
                Is.EqualTo("Easy"));

            Assert.That(calc.Interpret(0.75),
                Is.EqualTo("Average"));

            Assert.That(calc.Interpret(0.25),
                Is.EqualTo("Average"));

            Assert.That(calc.Interpret(0.24),
                Is.EqualTo("Difficult"));
        }

        [Test]
        // Verify difficulty zero responses does not crash.
        public void Difficulty_ZeroResponses_DoesNotCrash()
        {
            Assert.That(
                new DifficultyCalculator().Calculate(0, 0),
                Is.EqualTo(0));
        }

        // ========================================
        // DISCRIMINATION TESTS
        // ========================================

        [Test]
        // Verify discrimination project document example.
        public void Discrimination_ProjectDocumentExample()
        {
            var calc = new DiscriminationCalculator();

            double d = calc.Calculate(25, 18, 27);

            Assert.That(d,
                Is.EqualTo(0.259).Within(0.001));

            Assert.That(calc.Interpret(d),
                Is.EqualTo("Marginal"));

            Assert.That(calc.Flag(d),
                Is.EqualTo("Revise"));
        }

        [Test]
        // Verify discrimination group sizes.
        public void Discrimination_GroupSizes()
        {
            var calc = new DiscriminationCalculator();

            Assert.That(calc.GroupSize(100), Is.EqualTo(27));
            Assert.That(calc.GroupSize(30), Is.EqualTo(8));
            Assert.That(calc.GroupSize(60), Is.EqualTo(16));
            Assert.That(calc.GroupSize(0), Is.EqualTo(0));
        }

        [TestCase(0.40, "Very Good", "")]
        [TestCase(0.30, "Good", "")]
        [TestCase(0.20, "Marginal", "Revise")]
        [TestCase(0.19, "Poor", "Discard")]
        [TestCase(-0.50, "Poor", "Discard")]
        // Verify discrimination levels and flags.
        public void Discrimination_LevelsAndFlags(
            double d, string interpretation, string flag)
        {
            var calc = new DiscriminationCalculator();

            Assert.That(calc.Interpret(d),
                Is.EqualTo(interpretation));

            Assert.That(calc.Flag(d),
                Is.EqualTo(flag));
        }

        [Test]
        // Verify discrimination zero group does not crash.
        public void Discrimination_ZeroGroup_DoesNotCrash()
        {
            var calc = new DiscriminationCalculator();

            Assert.That(calc.Calculate(0, 0, 0),
                Is.EqualTo(0));
        }

        // ========================================
        // ITEM ANALYSIS TESTS
        // ========================================

        [Test]
        // Verify item analysis ladder group sizes.
        public void ItemAnalysis_Ladder_GroupSizes()
        {
            var result = new ItemAnalyzer()
                .Analyze(Ladder(30));

            Assert.That(result.StudentCount, Is.EqualTo(30));
            Assert.That(result.GroupSize, Is.EqualTo(8));
            Assert.That(result.Items.Count, Is.EqualTo(30));
            Assert.That(result.IsReliable, Is.True);
        }

        [TestCase(1, 0.9667, 0.125, "Easy", "Poor", "Discard")]
        [TestCase(2, 0.9333, 0.250, "Easy", "Marginal", "Revise")]
        [TestCase(3, 0.9000, 0.375, "Easy", "Good", "")]
        [TestCase(5, 0.8333, 0.625, "Easy", "Very Good", "")]
        [TestCase(10, 0.6667, 1.000, "Average", "Very Good", "")]
        [TestCase(25, 0.1667, 0.625, "Difficult", "Very Good", "")]
        [TestCase(30, 0.0000, 0.000, "Difficult", "Poor", "Discard")]
        // Verify item analysis hand computed values.
        public void ItemAnalysis_HandComputedValues(
            int questionId,
            double expectedP,
            double expectedD,
            string level,
            string interpretation,
            string flag)
        {
            var result = new ItemAnalyzer()
                .Analyze(Ladder(30));

            var item = Item(result, questionId);

            Assert.That(item.Difficulty,
                Is.EqualTo(expectedP).Within(0.0001));

            Assert.That(item.Discrimination,
                Is.EqualTo(expectedD).Within(0.0001));

            Assert.That(item.DifficultyLevel,
                Is.EqualTo(level));

            Assert.That(item.Interpretation,
                Is.EqualTo(interpretation));

            Assert.That(item.Flag,
                Is.EqualTo(flag));
        }

        [Test]
        // Verify item analysis small sample not reliable.
        public void ItemAnalysis_SmallSample_NotReliable()
        {
            var result = new ItemAnalyzer()
                .Analyze(Ladder(10));

            Assert.That(result.StudentCount, Is.EqualTo(10));
            Assert.That(result.IsReliable, Is.False);
        }

        [Test]
        // Verify item analysis empty responses.
        public void ItemAnalysis_EmptyResponses()
        {
            var result = new ItemAnalyzer()
                .Analyze(new List<ItemResponse>());

            Assert.That(result.Items.Count, Is.EqualTo(0));
        }

        // ========================================
        // DISTRACTOR ANALYSIS TESTS
        // ========================================

        [Test]
        // Verify distractors item5.
        public void Distractors_Item5()
        {
            List<ChoiceStatistic> c = new ItemAnalyzer()
                .AnalyzeChoices(
                Ladder(30),
                5,
                new List<int> { 51, 52 },
                51);

            Assert.That(c[0].Total, Is.EqualTo(25));
            Assert.That(c[0].Upper, Is.EqualTo(8));
            Assert.That(c[0].Lower, Is.EqualTo(3));
            Assert.That(c[0].IsCorrect, Is.True);

            Assert.That(c[1].Total, Is.EqualTo(5));
            Assert.That(c[1].Upper, Is.EqualTo(0));
            Assert.That(c[1].Lower, Is.EqualTo(5));
            Assert.That(c[1].IsCorrect, Is.False);
        }

        // ========================================
        // CLASS STATISTICS TESTS
        // ========================================

        private static readonly List<double> Sample =
            new List<double> { 2, 4, 4, 4, 5, 5, 7, 9 };

        [Test]
        // Verify class statistics mean median mode sd.
        public void ClassStatistics_MeanMedianModeSd()
        {
            var s = new ClassStatistics();

            Assert.That(s.Mean(Sample),
                Is.EqualTo(5.0).Within(0.0001));

            Assert.That(s.Median(Sample),
                Is.EqualTo(4.5).Within(0.0001));

            Assert.That(s.Mode(Sample),
                Is.EqualTo(new List<double> { 4 }));

            Assert.That(s.StandardDeviation(Sample),
                Is.EqualTo(2.0).Within(0.0001));
        }

        [Test]
        // Verify class statistics no mode when all different.
        public void ClassStatistics_NoModeWhenAllDifferent()
        {
            var s = new ClassStatistics();

            Assert.That(
                s.Mode(new List<double> { 1, 2, 3 }).Count,
                Is.EqualTo(0));
        }

        [Test]
        // Verify class statistics empty list does not crash.
        public void ClassStatistics_EmptyList_DoesNotCrash()
        {
            var s = new ClassStatistics();
            var empty = new List<double>();

            Assert.That(s.Mean(empty), Is.EqualTo(0));
            Assert.That(s.Median(empty), Is.EqualTo(0));
            Assert.That(s.StandardDeviation(empty), Is.EqualTo(0));
        }

        [Test]
        // Verify class statistics percentile rank.
        public void ClassStatistics_PercentileRank()
        {
            var values = Enumerable.Range(1, 10)
                .Select(v => (double)v)
                .ToList();

            Assert.That(
                new ClassStatistics().PercentileRank(values, 5),
                Is.EqualTo(45.0).Within(0.0001));
        }

        [Test]
        // Verify class statistics percentile value nearest rank.
        public void ClassStatistics_PercentileValue_NearestRank()
        {
            var values = Enumerable.Range(1, 10)
                .Select(v => (double)v)
                .ToList();

            var s = new ClassStatistics();

            Assert.That(s.PercentileValue(values, 90),
                Is.EqualTo(9.0).Within(0.0001));

            Assert.That(s.PercentileValue(values, 50),
                Is.EqualTo(5.0).Within(0.0001));
        }

        [Test]
        // Verify class statistics histogram.
        public void ClassStatistics_Histogram()
        {
            var values = new List<double>
            {
                40, 50, 60, 70, 75,
                80, 85, 90, 100
            };

            var bins = new ClassStatistics()
                .Histogram(values);

            Assert.That(bins.Count, Is.EqualTo(8));

            Assert.That(
                bins.Select(b => b.Count).ToArray(),
                Is.EqualTo(new[] { 1, 1, 1, 1, 1, 1, 1, 2 }));

            Assert.That(bins.Sum(b => b.Count),
                Is.EqualTo(values.Count));
        }

        // ========================================
        // GRADING TESTS
        // ========================================

        [TestCase(100, "A")]
        [TestCase(90, "A")]
        [TestCase(89.99, "B")]
        [TestCase(85, "B")]
        [TestCase(84.99, "C")]
        [TestCase(80, "C")]
        [TestCase(79.99, "D")]
        [TestCase(75, "D")]
        [TestCase(74.99, "F")]
        [TestCase(0, "F")]
        // Verify grade scale boundaries.
        public void GradeScale_Boundaries(
            double percentage, string expected)
        {
            Assert.That(
                GradeScale.Default().LetterFor(percentage),
                Is.EqualTo(expected));
        }

        // ========================================
        // SCORING TESTS
        // ========================================

        [Test]
        // Verify score calculator passing score.
        public void ScoreCalculator_PassingScore()
        {
            var result = new ScoreCalculator()
                .Calculate(41, 50, 75, GradeScale.Default());

            Assert.That(result.RawScore, Is.EqualTo(41));
            Assert.That(result.TotalPoints, Is.EqualTo(50));
            Assert.That(result.Percentage, Is.EqualTo(82));
            Assert.That(result.LetterGrade, Is.EqualTo("C"));
            Assert.That(result.Passed, Is.True);
        }

        [Test]
        // Verify score calculator failing score.
        public void ScoreCalculator_FailingScore()
        {
            var result = new ScoreCalculator()
                .Calculate(30, 50, 75, GradeScale.Default());

            Assert.That(result.Percentage, Is.EqualTo(60));
            Assert.That(result.LetterGrade, Is.EqualTo("F"));
            Assert.That(result.Passed, Is.False);
        }

        [Test]
        // Verify score calculator exact passing score.
        public void ScoreCalculator_ExactPassingScore()
        {
            var result = new ScoreCalculator()
                .Calculate(75, 100, 75, GradeScale.Default());

            Assert.That(result.Percentage, Is.EqualTo(75));
            Assert.That(result.LetterGrade, Is.EqualTo("D"));
            Assert.That(result.Passed, Is.True);
        }

        [Test]
        // Verify score calculator zero total does not crash.
        public void ScoreCalculator_ZeroTotal_DoesNotCrash()
        {
            var result = new ScoreCalculator()
                .Calculate(0, 0, 75, GradeScale.Default());

            Assert.That(result.Percentage, Is.EqualTo(0));
            Assert.That(result.LetterGrade, Is.EqualTo("F"));
            Assert.That(result.Passed, Is.False);
        }

        [Test]
        // Verify scoring build answers correct wrong and blank.
        public void Scoring_BuildAnswers_CorrectWrongAndBlank()
        {
            MultipleChoiceQuestion Make(int id)
            {
                var q = new MultipleChoiceQuestion
                {
                    QuestionId = id,
                    Points = 1
                };

                q.Choices.Add(new QuestionChoice
                {
                    ChoiceId = id * 10 + 1,
                    IsCorrect = true
                });

                q.Choices.Add(new QuestionChoice
                {
                    ChoiceId = id * 10 + 2,
                    IsCorrect = false
                });

                return q;
            }

            var questions = new List<MultipleChoiceQuestion>
            {
                Make(1),
                Make(2),
                Make(3)
            };

            var chosen = new Dictionary<int, int>
            {
            { 1, 11 },
            { 2, 22 }
            };

            var manager =
                new App.BLL.Managers.ScoringManager(null, null);

            List<StudentAnswer> a =
                manager.BuildAnswers(questions, chosen);

            Assert.That(a[0].PointsEarned, Is.EqualTo(1.0));
            Assert.That(a[1].PointsEarned, Is.EqualTo(0.0));
            Assert.That(a[2].ChoiceId, Is.Null);
            Assert.That(a[2].PointsEarned, Is.EqualTo(0.0));
        }

    }
}


using System;

namespace App.BLL.Strategies
{
    public class ScoreResult
    {
        public double RawScore { get; set; }
        public double TotalPoints { get; set; }
        public double Percentage { get; set; }
        public string LetterGrade { get; set; }
        public bool Passed { get; set; }
    }

    public class ScoreCalculator
    {
        public ScoreResult Calculate(
            double rawScore,
            double totalPoints,
            double passingPercent,
            GradeScale scale)
        {
            double percentage = totalPoints <= 0
                ? 0
                : Math.Round(
                    rawScore / totalPoints * 100.0, 2);

            return new ScoreResult
            {
                RawScore = rawScore,
                TotalPoints = totalPoints,
                Percentage = percentage,
                LetterGrade = scale.LetterFor(percentage),
                Passed = percentage >= passingPercent
            };
        }
    }
}

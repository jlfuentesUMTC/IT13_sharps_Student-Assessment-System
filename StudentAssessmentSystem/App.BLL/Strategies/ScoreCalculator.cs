using System;

namespace App.BLL.Strategies
{
    // Define score result.
    public class ScoreResult
    {
        // Keep the required values and services.
        public double RawScore { get; set; }
        public double TotalPoints { get; set; }
        public double Percentage { get; set; }
        public string LetterGrade { get; set; }
        public bool Passed { get; set; }
    }

    // Define score calculator.
    public class ScoreCalculator
    {
        // Calculate the data.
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

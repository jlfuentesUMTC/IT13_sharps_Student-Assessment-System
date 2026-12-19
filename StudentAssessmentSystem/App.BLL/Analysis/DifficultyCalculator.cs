using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BLL.Analysis
{
    // Define difficulty calculator.
    public class DifficultyCalculator
    {
        // Keep the required values and services.
        private readonly AnalysisSettings settings;

        // Set up the difficulty calculator.
        public DifficultyCalculator(AnalysisSettings settings = null)
        {
            this.settings = settings ?? new AnalysisSettings();
        }

        // Calculate the data.
        public double Calculate(int correctCount, int totalCount)
        {
            if (totalCount <= 0)
                return 0;

            return (double)correctCount / totalCount;
        }

        // Find the interpretation for the value.
        public string Interpret(double p)
        {
            if (p > settings.EasyAbove)
                return "Easy";

            if (p < settings.DifficultBelow)
                return "Difficult";

            return "Average";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BLL.Analysis
{
    public class DifficultyCalculator
    {
        private readonly AnalysisSettings settings;

        public DifficultyCalculator(AnalysisSettings settings = null)
        {
            this.settings = settings ?? new AnalysisSettings();
        }

        public double Calculate(int correctCount, int totalCount)
        {
            if (totalCount <= 0)
                return 0;

            return (double)correctCount / totalCount;
        }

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
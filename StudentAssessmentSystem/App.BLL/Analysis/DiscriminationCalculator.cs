using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BLL.Analysis
{
    public class DiscriminationCalculator
    {
        private readonly AnalysisSettings settings;

        public DiscriminationCalculator(AnalysisSettings settings = null)
        {
            this.settings = settings ?? new AnalysisSettings();
        }

        public int GroupSize(int totalStudents)
        {
            if (totalStudents <= 0)
                return 0;

            int n = (int)Math.Round(
                totalStudents * settings.GroupFraction,
                MidpointRounding.AwayFromZero);

            return Math.Max(1, n);
        }

        public double Calculate(
            int upperCorrect,
            int lowerCorrect,
            int groupSize)
        {
            if (groupSize <= 0)
                return 0;

            return ((double)upperCorrect / groupSize)
                 - ((double)lowerCorrect / groupSize);
        }

        public string Interpret(double d)
        {
            d = Math.Round(d, 3);

            if (d >= settings.VeryGoodFrom)
                return "Very Good";

            if (d >= settings.GoodFrom)
                return "Good";

            if (d >= settings.MarginalFrom)
                return "Marginal";

            return "Poor";
        }

        public string Flag(double d)
        {
            d = Math.Round(d, 3);

            if (d >= settings.GoodFrom)
                return "";

            if (d >= settings.MarginalFrom)
                return "Revise";

            return "Discard";
        }
    }
}
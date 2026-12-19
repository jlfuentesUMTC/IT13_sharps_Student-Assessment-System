using System;
using System.Collections.Generic;
using System.Linq;

namespace App.BLL.Strategies
{
    // Define grade range.
    public class GradeRange
    {
        // Keep the required values and services.
        public string Letter { get; set; }
        public double MinPercent { get; set; }
        public double MaxPercent { get; set; }
    }

    // Define grade scale.
    public class GradeScale
    {
        // Keep the required values and services.
        public List<GradeRange> Ranges { get; private set; }

        // Set up the grade scale.
        public GradeScale(IEnumerable<GradeRange> ranges)
        {
            Ranges = ranges
                .OrderByDescending(r => r.MinPercent)
                .ToList();
        }

        // Handle default.
        public static GradeScale Default()
        {
            return new GradeScale(new List<GradeRange>
            {
                new GradeRange
                {
                    Letter = "A",
                    MinPercent = 90,
                    MaxPercent = 100
                },

                new GradeRange
                {
                    Letter = "B",
                    MinPercent = 85,
                    MaxPercent = 89.99
                },

                new GradeRange
                {
                    Letter = "C",
                    MinPercent = 80,
                    MaxPercent = 84.99
                },

                new GradeRange
                {
                    Letter = "D",
                    MinPercent = 75,
                    MaxPercent = 79.99
                },

                new GradeRange
                {
                    Letter = "F",
                    MinPercent = 0,
                    MaxPercent = 74.99
                }
            });
        }

        // Handle letter for.
        public string LetterFor(double percentage)
        {
            double p = Math.Round(percentage, 2);

            // Process each r.
            foreach (GradeRange r in Ranges)
            {
                if (p >= r.MinPercent)
                    return r.Letter;
            }

            return Ranges.Last().Letter;
        }
    }
}

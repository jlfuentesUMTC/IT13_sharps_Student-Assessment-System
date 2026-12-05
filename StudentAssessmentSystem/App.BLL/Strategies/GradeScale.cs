
using System;
using System.Collections.Generic;
using System.Linq;

namespace App.BLL.Strategies
{
    public class GradeRange
    {
        public string Letter { get; set; }
        public double MinPercent { get; set; }
        public double MaxPercent { get; set; }
    }

    public class GradeScale
    {
        public List<GradeRange> Ranges { get; private set; }

        public GradeScale(IEnumerable<GradeRange> ranges)
        {
            Ranges = ranges
                .OrderByDescending(r => r.MinPercent)
                .ToList();
        }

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

        public string LetterFor(double percentage)
        {
            double p = Math.Round(percentage, 2);

            foreach (GradeRange r in Ranges)
            {
                if (p >= r.MinPercent)
                    return r.Letter;
            }

            return Ranges.Last().Letter;
        }
    }
}

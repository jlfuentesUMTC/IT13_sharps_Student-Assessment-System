using System;
using System.Collections.Generic;
using System.Linq;
using App.Models.Results;

namespace App.BLL.Analysis
{
    // Define class statistics.
    public class ClassStatistics
    {
        // Handle mean.
        public double Mean(IList<double> values)
        {
            return values.Count == 0 ? 0 : values.Average();
        }

        // Handle median.
        public double Median(IList<double> values)
        {
            // Handle an empty list.
            if (values.Count == 0)
                return 0;

            List<double> s = values.OrderBy(v => v).ToList();

            int mid = s.Count / 2;

            return s.Count % 2 == 1
                ? s[mid]
                : (s[mid - 1] + s[mid]) / 2.0;
        }

        // Handle mode.
        public List<double> Mode(IList<double> values)
        {
            var groups = values.GroupBy(v => v)
                .Select(g => new
                {
                    Value = g.Key,
                    Count = g.Count()
                }).ToList();

            // Handle an empty list.
            if (groups.Count == 0)
                return new List<double>();

            int max = groups.Max(g => g.Count);

            if (max == 1)
                return new List<double>();

            return groups.Where(g => g.Count == max)
                .Select(g => g.Value)
                .OrderBy(v => v)
                .ToList();
        }

        // Handle standard deviation.
        public double StandardDeviation(IList<double> values)
        {
            // Handle an empty list.
            if (values.Count == 0)
                return 0;

            // Calculate the mean score.
            double mean = values.Average();

            double sumSquares = values.Sum(v =>
                (v - mean) * (v - mean));

            return Math.Sqrt(sumSquares / values.Count);
        }

        // Handle percentile rank.
        public double PercentileRank(
            IList<double> values, double score)
        {
            // Handle an empty list.
            if (values.Count == 0)
                return 0;

            int below = values.Count(v => v < score);

            int equal = values.Count(v => v == score);

            return (below + 0.5 * equal)
            / values.Count * 100.0;
        }

        // Handle percentile value.
        public double PercentileValue(
            IList<double> values, double p)
        {
            // Handle an empty list.
            if (values.Count == 0)
                return 0;

            List<double> s = values
                .OrderBy(v => v)
                .ToList();

            int rank = (int)Math.Ceiling(
                p / 100.0 * s.Count);

            rank = Math.Max(1, Math.Min(s.Count, rank));

            return s[rank - 1];
        }

        // Handle histogram.
        public List<HistogramBin> Histogram(
            IList<double> percentages)
        {
            var bins = new List<HistogramBin>
            {
                new HistogramBin("<50", 0, 50),
                new HistogramBin("50-59", 50, 60),
                new HistogramBin("60-69", 60, 70),
                new HistogramBin("70-74", 70, 75),
                new HistogramBin("75-79", 75, 80),
                new HistogramBin("80-84", 80, 85),
                new HistogramBin("85-89", 85, 90),
                new HistogramBin("90-100", 90, 100.0001)
            };

            // Process each v.
            foreach (double v in percentages)
            {
                HistogramBin bin = bins.FirstOrDefault(
                    b => v >= b.Min && v < b.Max);

                if (bin != null)
                    bin.Count++;
            }

            return bins;
        }
    }
}

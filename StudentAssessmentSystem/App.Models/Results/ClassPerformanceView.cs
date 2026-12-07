using System.Collections.Generic;

namespace App.Models.Results
{
    public class HistogramBin
    {
        public HistogramBin(string label, double min, double max)
        {
            Label = label;
            Min = min;
            Max = max;
        }

        public string Label { get; private set; }
        public double Min { get; private set; }
        public double Max { get; private set; }
        public int Count { get; set; }
    }

    public class PercentileRow
    {
        public string Label { get; set; }
        public double Score { get; set; }
        public string Grade { get; set; }
    }

    public class ClassPerformanceView
    {
        public int StudentCount { get; set; }

        public Dictionary<int, string> WeakestTopics { get; }
            = new Dictionary<int, string>();

        public Dictionary<int, string> QuestionTopics { get; }
            = new Dictionary<int, string>();

        public double Mean { get; set; }

        public double Median { get; set; }

        public List<double> Modes { get; set; }
            = new List<double>();

        public double StandardDeviation { get; set; }

        public List<HistogramBin> Histogram { get; set; }
            = new List<HistogramBin>();

        public List<PercentileRow> Percentiles { get; }
            = new List<PercentileRow>();

        public List<TestResult> TopPerformers { get; set; }
            = new List<TestResult>();

        public List<TestResult> NeedIntervention { get; set; }
            = new List<TestResult>();
    }
}

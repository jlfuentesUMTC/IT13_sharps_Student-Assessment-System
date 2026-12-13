using System.Collections.Generic;

namespace App.Models.Academic
{
    public class GradeScaleRecord
    {
        public int ScaleId { get; set; }
        public string Letter { get; set; }
        public double MinPercent { get; set; }
        public double MaxPercent { get; set; }
    }

    public class AssessmentRuleSettings
    {
        public double PassingScore { get; set; } = 75;
        public double GroupFraction { get; set; } = 0.27;
        public int MinResponses { get; set; } = 30;
        public double EasyAbove { get; set; } = 0.75;
        public double DifficultBelow { get; set; } = 0.25;
        public double VeryGoodFrom { get; set; } = 0.40;
        public double GoodFrom { get; set; } = 0.30;
        public double MarginalFrom { get; set; } = 0.20;
    }
}

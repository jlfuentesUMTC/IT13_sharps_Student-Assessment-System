using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BLL.Analysis
{
    // Define analysis settings.
    public class AnalysisSettings
    {
        // Keep the required values and services.
        public double GroupFraction { get; set; } = 0.27;
        public int MinResponses { get; set; } = 30;
        public double EasyAbove { get; set; } = 0.75;
        public double DifficultBelow { get; set; } = 0.25;
        public double VeryGoodFrom { get; set; } = 0.40;
        public double GoodFrom { get; set; } = 0.30;
        public double MarginalFrom { get; set; } = 0.20;
    }
}

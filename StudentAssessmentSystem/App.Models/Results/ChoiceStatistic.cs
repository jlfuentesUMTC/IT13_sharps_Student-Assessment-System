using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Models.Results
{
    // Define choice statistic.
    public class ChoiceStatistic
    {
        // Store the record details.
        public int ChoiceId { get; set; }
        public string Letter { get; set; }
        public bool IsCorrect { get; set; }
        public int Total { get; set; }
        public int Upper { get; set; }
        public int Lower { get; set; }
    }
}

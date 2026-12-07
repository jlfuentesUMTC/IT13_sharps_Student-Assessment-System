using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Models.Results
{
    public class ChoiceStatistic
    {
        public int ChoiceId { get; set; }
        public string Letter { get; set; }
        public bool IsCorrect { get; set; }
        public int Total { get; set; }
        public int Upper { get; set; }
        public int Lower { get; set; }
    }
}

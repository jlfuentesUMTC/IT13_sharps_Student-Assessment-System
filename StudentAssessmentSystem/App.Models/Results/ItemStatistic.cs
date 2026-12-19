using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Models.Results
{
    // Define item statistic.
    public class ItemStatistic
    {
        // Store the record details.
        public int QuestionId { get; set; }
        public int ItemNumber { get; set; }
        public int Responses { get; set; }
        public int CorrectCount { get; set; }
        public double Difficulty { get; set; }
        public string DifficultyLevel { get; set; }
        public double Discrimination { get; set; }
        public string Interpretation { get; set; }
        public string Flag { get; set; }
        public int UpperCorrect { get; set; }
        public int LowerCorrect { get; set; }
    }
}

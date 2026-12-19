using System.Collections.Generic;
using System.Linq;

namespace App.Models.Results
{
    // Define item analysis result.
    public class ItemAnalysisResult
    {
        // Store the record details.
        public int StudentCount { get; set; }
        public int GroupSize { get; set; }
        public bool IsReliable { get; set; }

        public List<ItemStatistic> Items { get; }
        = new List<ItemStatistic>();

        public int EasyCount
        {
            get
            {
                return Items.Count(i => i.DifficultyLevel == "Easy");
            }
        }

        public int AverageCount
        {
            get
            {
                return Items.Count(i => i.DifficultyLevel == "Average");
            }
        }

        public int DifficultCount
        {
            get
            {
                return Items.Count(i => i.DifficultyLevel == "Difficult");
            }
        }

        public int FlaggedCount
        {
            get
            {
                return Items.Count(i => i.Flag != "");
            }
        }
    }
}

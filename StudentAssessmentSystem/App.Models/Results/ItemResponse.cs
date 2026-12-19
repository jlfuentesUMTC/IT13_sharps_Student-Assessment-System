// Provisional contract inferred from the backend guide, page 20.
// Replace/reconcile with Joenard's canonical class before merging.
namespace App.Models.Results
{
    // Define item response.
    public class ItemResponse
    {
        // Store the record details.
        public int StudentId { get; set; }
        public int QuestionId { get; set; }
        public int? ChoiceId { get; set; }
        public bool IsCorrect { get; set; }
        public double PointsEarned { get; set; }
    }
}

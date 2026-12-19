namespace App.Models.Academic
{
    // Define lookup item.
    public class LookupItem
    {
        // Store the record details.
        public int Id { get; set; }
        public string Name { get; set; }
        // Optional account identifier for student-account lookup rows.
        // Kept separate from the display name so the dialog never parses names.
        public string AccountUsername { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return Name;
        }
    }
}

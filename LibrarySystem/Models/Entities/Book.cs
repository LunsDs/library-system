namespace LibrarySystem.Models.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? ImageFileName { get; set; }
        public List<string> Tags { get; set; } = new();
        public int TotalCopies { get; set; } = 5;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //Relacje
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public ICollection<BookQueueEntry> QueueEntries { get; set; } = new List<BookQueueEntry>();


    }
}

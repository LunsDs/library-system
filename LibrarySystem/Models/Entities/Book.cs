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
    }
}

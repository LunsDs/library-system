namespace LibrarySystem.Models.Entities;

public class BookQueueEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.Now;
}
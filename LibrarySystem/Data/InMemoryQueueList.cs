using LibrarySystem.Models.Entities;

namespace LibrarySystem.Data;

public static class InMemoryQueueList
{
    public static List<BookQueueEntry> QueueEntries = new List<BookQueueEntry>
    {
        new BookQueueEntry
        {
            Id = 1,
            UserId = 1,
            BookId = 4,
            JoinedAt = DateTime.Now.AddDays(-3)
        }
    };
}
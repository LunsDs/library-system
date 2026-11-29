namespace LibrarySystem.Models.ViewModels.AccountViewModels;

public class UserQueueViewModel
{
    public int QueueId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
    public int PositionInQueue { get; set; } 
}   
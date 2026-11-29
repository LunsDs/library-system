namespace LibrarySystem.Models.ViewModels.AccountViewModels;

public class LoanHistoryViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }        
    public DateTime ReturnDate { get; set; }     
    public decimal PenaltyAmount { get; set; }   
    public bool WasLate { get; set; }
}
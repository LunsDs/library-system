namespace LibrarySystem.Models.ViewModels.LibrarianViewModels;

public class BookStockViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int TotalCopies { get; set; } = 5;
    public int BorrowedCopies { get; set; }
    public int AvailableCopies => TotalCopies - BorrowedCopies;
}
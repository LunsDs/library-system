namespace LibrarySystem.Models.ViewModels.AccountViewModels;

public class UserLoansViewModel
{
    public List<ShelfItemViewModel> ShelfItems { get; set; } = new();
    public List<ActiveLoanViewModel> ActiveLoans { get; set; } = new();
}

public class ShelfItemViewModel
{
    public int CopyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime ReadyUntil { get; set; }
}

public class ActiveLoanViewModel
{
    public int LoanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public bool CanExtend { get; set; }
}
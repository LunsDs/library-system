namespace LibrarySystem.Models.ViewModels.CatalogViewModels;

public class BookListViewModel
{
    public List<BookItemViewModel> Books { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string? Query { get; set; }
    public string? SelectedTag { get; set; }
}
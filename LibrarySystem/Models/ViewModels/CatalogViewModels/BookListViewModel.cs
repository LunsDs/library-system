using LibrarySystem.Models.Entities;

namespace LibrarySystem.Models.ViewModels;

public class BookListViewModel
{
    public IReadOnlyCollection<Book> Books { get; set; } = Array.Empty<Book>();
    public string? Query { get; set; }
}
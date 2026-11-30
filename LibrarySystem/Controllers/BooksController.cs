using LibrarySystem.Data;
using LibrarySystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    public class BooksController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? query)
        {
            var books = InMemoryBookList.Books;

            if (!string.IsNullOrWhiteSpace(query))
            {
                var search = query.Trim();
                books = books
                    .Where(book =>
                        book.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        book.Author.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        book.ISBN.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var model = new BookListViewModel
            {
                Books = books,
                Query = query
            };

            return View(model);
        }
    }
}
using LibrarySystem.Data;
using LibrarySystem.Models.Entities;
using LibrarySystem.Models.ViewModels.CatalogViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _dbContext;

        public BooksController(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? query, string? tag)
        {
            var allBooks = await _dbContext.Books.AsNoTracking().ToListAsync();
            IEnumerable<Book> books = allBooks;

            if (!string.IsNullOrWhiteSpace(query))
            {
                var search = query.Trim();
                books = books.Where(book =>
                    book.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    book.Author.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    book.ISBN.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                books = books.Where(book => book.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase));
            }

            var model = new BookListViewModel
            {
                Books = books.Select(book => new BookItemViewModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    ImageUrl = string.IsNullOrWhiteSpace(book.ImageFileName)
                        ? Url.Content("~/pictures/placeholder.svg")
                        : Url.Content($"~/pictures/{book.ImageFileName}"),
                    Tags = book.Tags.ToList()
                }).ToList(),
                Tags = allBooks
                    .SelectMany(book => book.Tags)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(bookTag => bookTag)
                    .ToList(),
                Query = query,
                SelectedTag = tag
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _dbContext.Books.AsNoTracking().FirstOrDefaultAsync(book => book.Id == id);
            if (book is null)
            {
                return NotFound();
            }

            var model = new BookDetailsViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                ImageUrl = string.IsNullOrWhiteSpace(book.ImageFileName)
                    ? Url.Content("~/pictures/placeholder.svg")
                    : Url.Content($"~/pictures/{book.ImageFileName}"),
                Tags = book.Tags.ToList()
            };

            return View(model);
        }
    }
}
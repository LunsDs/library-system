using LibrarySystem.Data;
using LibrarySystem.Models.Enums;
using LibrarySystem.Models.ViewModels.LibrarianViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    [Authorize(Roles = "Librarian, Admin")]
    public class LibrarianController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ManageBooks()
        {
            var model = InMemoryBookList.Books.Select(b => new BookStockViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                TotalCopies = 5,

                BorrowedCopies = InMemoryLoanList.Loans.Count(l =>
                    l.BookId == b.Id &&
                    (l.Status == LoanStatus.Active || l.Status == LoanStatus.ReservedOnShelf))
            }).ToList();
            return View(model);
        }

        [HttpGet]
        public IActionResult PendingReaders()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Operations()
        {
            return View();
        }

    }
}

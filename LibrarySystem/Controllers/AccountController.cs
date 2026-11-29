using LibrarySystem.Data;
using LibrarySystem.Models.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LibrarySystem.Models.Enums;

namespace LibrarySystem.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        // Profile page
        [HttpGet]
        public IActionResult Profile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound("Nie znaleziono profilu użytkownika.");
            }

            

            var model = new ProfileViewModel
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
            return View(model);
        }
        // Edit profile
        [HttpGet]
        public IActionResult EditProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }
            var model = new EditProfileViewModel
            {
                Username = user.Username,
                Email = user.Email
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            if (InMemoryUserList.Users.Any(u => u.Id != userId && u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Email", "Ten adres e-mail jest już zajęty przez inne konto.");
                return View(model);
            }

            if (InMemoryUserList.Users.Any(u => u.Id != userId && u.Username.Equals(model.Username, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Username", "Ta nazwa użytkownika jest już zajęta.");
                return View(model);
            }

            user.Username = model.Username;
            user.Email = model.Email;

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal
            );

            TempData["SuccessMessage"] = "Twój profil został pomyślnie zaktualizowany!";
            return RedirectToAction("Profile");

        }

        // Change password
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Password != model.CurrentPassword)
            {
                ModelState.AddModelError("CurrentPassword", "Aktualne hasło jest nieprawidłowe.");
                return View(model);
            }
            if (model.CurrentPassword == model.NewPassword)
            {
                ModelState.AddModelError("NewPassword", "Nowe hasło musi różnić się od aktualnego hasła.");
                return View(model);
            }

            user.Password = model.NewPassword;

            TempData["SuccessMessage"] = "Twoje hasło zostało pomyślnie zmienione!";
            return RedirectToAction("Profile");
        }

        //Loans list 
        [HttpGet]
        public IActionResult Loans()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            //DAŁOBY SIE DODAĆ ZAPYTANIE WHERE Z USERLOANS DO LIST, ALE TAK JEST PRZEJRZYSCIEJ
            //wszystkie wyporzyczenia konkretnego jednego użytkownika

            var userLoans = InMemoryLoanList.Loans.Where(l => l.UserId  == userId).ToList();

            //lista ksiazek oczekującyhc na odebranie
            var shelfList = userLoans
               .Where(l => l.Status == LoanStatus.ReservedOnShelf)
               .Select(l => new ShelfItemViewModel
               {
                   Title = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Title ?? "Nieznana",
                   Author = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Author ?? "Nieznany",
                   ReadyUntil = l.PickupDeadline ?? DateTime.Now

               })
               .ToList();

            //lista ksiazek wypożyczonych 
            var activeList = userLoans
                .Where(l => l.Status == LoanStatus.Active)
                .Select(l => new ActiveLoanViewModel
                {
                    LoanId = l.Id,
                    Title = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Title ?? "Nieznana",
                    Author = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Author ?? "Nieznany",
                    DueDate = l.DueDate ?? DateTime.Now,
                    CanExtend = (l.DueDate.HasValue && l.DueDate.Value > DateTime.Now)
                })
                .ToList();

            // obiekt posiadający dwie listy (porzebny bo widoki moga przyjmować tylko jedne @model)
            var model = new UserLoansViewModel();

            model.ShelfItems = shelfList;
            model.ActiveLoans = activeList;

            return View(model);
        }

        //ExtendLoan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExtendLoan(int Id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var loan = InMemoryLoanList.Loans.FirstOrDefault(l => l.Id == Id && l.UserId == userId);

            if (loan == null)
            {
                return NotFound();
            }

            if (loan.Status != LoanStatus.Active || !loan.DueDate.HasValue || (loan.DueDate.HasValue && loan.DueDate.Value <= DateTime.Now))
            {
                TempData["ErrorMessage"] = "Nie można przedłużyć tego wypożyczenia (przekroczono termin zwrotu).";
                return RedirectToAction("Loans");
            }


            loan.DueDate = loan.DueDate.Value.AddDays(14);

            TempData["SuccessMessage"] = "Pomyślnie przedłużono termin zwrotu książki o kolejne 14 dni!";

            return RedirectToAction("Loans");
        }

        // History
        [HttpGet]
        public IActionResult History()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var returnedLoans = InMemoryLoanList.Loans
                .Where(l => l.UserId == userId && l.Status == LoanStatus.Returned)
                .ToList();


            var model = returnedLoans.Select(l => new LoanHistoryViewModel
            {
                Title = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Title ?? "Nieznana",
                Author = InMemoryBookList.Books.FirstOrDefault(b => b.Id == l.BookId)?.Author ?? "Nieznany",
                DueDate = l.DueDate ?? DateTime.Now,
                ReturnDate = l.ReturnDate ?? DateTime.Now,
                PenaltyAmount = l.PenaltyAmount,
                WasLate = (l.ReturnDate.HasValue && l.DueDate.HasValue && l.ReturnDate.Value > l.DueDate.Value)
            })
            .ToList();

            return View(model);
        }
        // Queue
        [HttpGet]
        public IActionResult Queue()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var userQueue = InMemoryQueueList.QueueEntries
                .Where(q => q.UserId == userId)
                .ToList();

            var model = userQueue.Select(q => new UserQueueViewModel
            {
                QueueId = q.Id,
                Title = InMemoryBookList.Books.FirstOrDefault(b => b.Id == q.BookId)?.Title ?? "Nieznana",
                Author = InMemoryBookList.Books.FirstOrDefault(b => b.Id == q.BookId)?.Author ?? "Nieznany",
                JoinedAt = q.JoinedAt,
                PositionInQueue = InMemoryQueueList.QueueEntries.Count(entry => entry.BookId == q.BookId && entry.JoinedAt <= q.JoinedAt)
            })
            .ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelQueue(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }
            var entry = InMemoryQueueList.QueueEntries
                .FirstOrDefault(q => q.Id == id && q.UserId == userId);
            if (entry == null)
            {
                return NotFound();
            }
            // Usuwamy czytelnika z kolejki
            InMemoryQueueList.QueueEntries.Remove(entry);
            TempData["SuccessMessage"] = "Pomyślnie zrezygnowano z kolejki do książki.";
            return RedirectToAction(nameof(Queue));
        }

    }
}

using LibrarySystem.Data;
using LibrarySystem.Models.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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


    }
}

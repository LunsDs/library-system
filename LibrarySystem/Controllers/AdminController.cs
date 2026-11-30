using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Models.ViewModels.AdminViewModels;
using LibrarySystem.Data;
using LibrarySystem.Models.Entities;
using LibrarySystem.Models.Enums;

namespace LibrarySystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    //Admin Settings
    [HttpGet]
    public IActionResult Settings()
    {
        var model = new LibrarySettingsViewModel();
        return View(model);
    }

    [HttpPost]
    public IActionResult Settings(LibrarySettingsViewModel model)
    {
        if(!ModelState.IsValid)
        {
            return View(model);
        }

        ViewBag.SuccessMessage = "Parametry biblioteki zostały zapisane";

        return View(model);
    }

    //User Menagment
    [HttpGet]
    public IActionResult Users()
    {
        // var model = new List<UserListViewModel>();
        //
        // foreach (var u in InMemoryUserList.Users)
        // {
        //    var vm = new UserListViewModel
        //    {
        //        Id = u.Id,
        //        Username = u.Username,
        //        Email = u.Email,
        //        Role = u.Role,
        //        IsBlocked = u.IsBlocked,
        //        IsApproved = u.IsApproved
        //    };
        //
        //    model.Add(vm);
        // }

        var model = InMemoryUserList.Users.Select(u => new UserListViewModel
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            Role = u.Role,
            IsBlocked = u.IsBlocked,
            IsApproved = u.IsApproved

        }).ToList();

        return View(model);
    }

    //User Menagment - activate user button
    [HttpPost]
    public IActionResult ApproveUser(int id)
    {
        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        user.IsApproved = true;

        TempData["SuccessMessage"] = $"Konto użytkownika {user.Username} zostało zatwierdzone!";
        return RedirectToAction("Users"); 
    }

    //user Menagmet - unblock user button
    [HttpPost]
    public IActionResult UnblockUser(int id)
    {
        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        user.IsBlocked = false;
        TempData["SuccessMessage"] = $"Konto użytkownika {user.Username} zostało odblokowane!";
        return RedirectToAction("Users");

    }

    //Block user 
    [HttpGet]
    public IActionResult BlockUser(int id)
    {
        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        var model = new BlockUserViewModel 
        { 
            Username = user.Username,
            Email = user.Email
       
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult BlockUser(int id, BlockUserViewModel model)
    {
        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.Username = user.Username;
            model.Email = user.Email;

            return View(model);
        }

        // dodać w przyszłości aktualizacje danych  reason i daytime
        user.IsBlocked = true;

        TempData["SuccessMessage"] = $"Zablokowano konto użytkownika {model.Username}. Powód: {model.Reason}";
        return RedirectToAction("Users");
    }

    //Edit User
    [HttpGet]
    public IActionResult EditUser(int id)
    {
        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var model = new EditUserViewModel
        {
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            IsBlocked = user.IsBlocked,
            IsApproved = user.IsApproved

        };

        return View(model);
    }

    [HttpPost]
    public IActionResult EditUser(int id, EditUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = InMemoryUserList.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        
        user.Username = model.Username;
        user.Email = model.Email;
        user.Role = model.Role;
        user.IsApproved = model.IsApproved;

        TempData["SuccessMessage"] = $"Zaktualizowano dane użytkownika {user.Username}";
        return RedirectToAction("Users");
        
    }

    // Employee List
  
    [HttpGet]
    public IActionResult Employees()
    {
        var model = InMemoryUserList.Users
            .Where(u => u.Role == UserRole.Librarian)
            .Select(u => new UserListViewModel
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                IsBlocked = u.IsBlocked,
                IsApproved = u.IsApproved
            })
            .ToList();

        return View(model);
    }

    // Create Employee
    [HttpGet]
    public IActionResult CreateEmployee()
    {
        var model = new CreateEmployeeViewModel();
        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateEmployee(CreateEmployeeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (InMemoryUserList.Users.Any(u => u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError("Email", "Użytkownik o takim adresie e-mail już istnieje w systemie.");
            return View(model);
        }

        if (InMemoryUserList.Users.Any(u => u.Username.Equals(model.Username, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError("Username", "Użytkownik o takiej nazwie już istnieje.");
            return View(model);
        }

        int nextId = 1;

        if (InMemoryUserList.Users.Any())
        {
            nextId = InMemoryUserList.Users.Max(u => u.Id) + 1;
        }

        var newEmployee = new User
        {
            Id = nextId,
            Username = model.Username,
            Email = model.Email,
            Password = model.Password,
            Role = UserRole.Librarian,
            IsApproved = true,
            IsBlocked = false,
            CreatedAt = DateTime.Now
        };

        InMemoryUserList.Users.Add(newEmployee);

        TempData["SuccessMessage"] = $"Pomyślnie utworzono konto pracownika: {newEmployee.Username}";
        return RedirectToAction("Employees");
    }

}

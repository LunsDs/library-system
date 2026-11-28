using System.ComponentModel.DataAnnotations;
using LibrarySystem.Models.Enums;

namespace LibrarySystem.Models.ViewModels.AccountViewModels;

public class ProfileViewModel
{
    [Display(Name = "Nazwa użytkownika")]
    public string Username { get; set; } = string.Empty;

    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Rola w systemie")]
    public UserRole Role { get; set; }

    [Display(Name = "Data dołączenia")]
    public DateTime CreatedAt { get; set; }

}

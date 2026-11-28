using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Models.ViewModels.AccountViewModels;
public class EditProfileViewModel
{
    [Required(ErrorMessage = "Nazwa użytkownika jest wymagana")]
    [Display(Name = "Nazwa użytkownika")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Wprowadz poprawny adres e-mail")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = string.Empty;
}

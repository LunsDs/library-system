using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Models.ViewModels.AdminViewModels;

public class CreateEmployeeViewModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa użytkownika musi mieć od 3 do 50 znaków.")]
    [Display(Name = "Nazwa użytkownika")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format adresu e-mail.")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło tymczasowe.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć co najmniej 6 znaków.")]
    [Display(Name = "Hasło tymczasowe")]
    public string Password { get; set; } = string.Empty;
}
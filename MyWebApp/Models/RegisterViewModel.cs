// Models/RegisterViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "NameRequired")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "PasswordRequired")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "PasswordMinLength")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Сonfirm password")]
        [Compare("Password", ErrorMessage = "PasswordsDoNotMatch")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Chek me out")]
        public bool RememberMe { get; set; } = false;
    }
}   
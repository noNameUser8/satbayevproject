using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Поле «Email» не должно быть пустым")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле «Пароль» не должно быть пустым")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль должен содержать минимум 8 символов")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Chek me out")]
        public bool RememberMe { get; set; } = false;
    }
}
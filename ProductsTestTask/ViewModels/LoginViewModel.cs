using System.ComponentModel.DataAnnotations;

namespace ProductsTestTask.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Поле Логин обязательно")]
        [Display(Name = "Логин")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Поле Пароль обязательно")]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = null!;

        [Display(Name = "Запомнить меня")]
        public bool RememberMe { get; set; }
    }
}

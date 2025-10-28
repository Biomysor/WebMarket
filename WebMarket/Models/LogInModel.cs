using System.ComponentModel.DataAnnotations;

namespace WebMarket.Models
{
    public class LogInModel
    {
        [StringLength(150)]
        [Required(ErrorMessage = "Введіть електронну адресу")]
        [UIHint("EmailAddress")]
        [Display(Name = "Електронна адреса")]
        [EmailAddress(ErrorMessage = "Некоректна електронна адреса!")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Введіть пароль!")]
        public string Password { get; set; } = null!;
    }
}

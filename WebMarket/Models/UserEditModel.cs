using System.ComponentModel.DataAnnotations;

namespace WebMarket.Models
{
    public class UserEditModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть ім'я")]
        [Display(Name = "Ім'я")]
        public string Fname { get; set; } = null!;

        [Required(ErrorMessage = "Вкажіть прізвище")]
        [Display(Name = "Прізвище")]
        public string Lname { get; set; } = null!;

        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; } = null!;

        [Display(Name = "Адреса доставки")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Введіть номер телефону")]
        [Phone(ErrorMessage = "Не правильний формат номеру")]
        [UIHint("PhoneNumber")]
        [Display(Name = "Номер телефону")]
        [StringLength(20)]
        public string? Phone { get; set; }
    }
}

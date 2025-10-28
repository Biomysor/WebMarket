using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMarket.Models
{
    public class RegistrationModel
    {
        [Required(ErrorMessage = "Введіть ім'я")]
        [Column("FName")]
        [StringLength(100)]
        [Display(Name = "Ім'я")]
        public string Fname { get; set; } = null!;

        [Required(ErrorMessage = "Введіть фамілію")]
        [Column("LName")]
        [StringLength(100)]
        [Display(Name = "Фамілія")]
        public string Lname { get; set; } = null!;

        [StringLength(150)]
        [Required(ErrorMessage = "Введіть електронну адресу")]
        [UIHint("EmailAddress")]
        [Display(Name = "Електронна адреса")]
        [EmailAddress(ErrorMessage = "Некоректна електронна адреса!")]
        public string Email { get; set; } = null!;

        [Phone(ErrorMessage = "Не правильний формат номеру")]
        [UIHint("PhoneNumber")]
        [Display(Name = "Номер телефону")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(200)]
        [Required(ErrorMessage = "Введіть пароль")]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = null!;

        [NotMapped]
        [Required(ErrorMessage = "Підтвердіть пароль")]
        [Display(Name = "Підтвердження пароля")]
        [Compare("Password", ErrorMessage = "Паролі не збігаються!")]
        public string ConfirmPassword { get; set; } = null!;

        [StringLength(200)]
        public string? Address { get; set; }


    }
}



using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Entities;

[Index("Email", Name = "UQ__Users__A9D105346BDA76CD", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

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
    [Display(Name = "Пароль")]
    public string PasswordHash { get; set; } = null!;

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? Role { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [InverseProperty("User")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    [InverseProperty("User")]
    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
}

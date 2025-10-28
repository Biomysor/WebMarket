using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Entities;

[Index("Email", Name = "UQ__Users__A9D105346BDA76CD", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [Column("FName")]
    [StringLength(100)]
    public string Fname { get; set; } = null!;

    [Column("LName")]
    [StringLength(100)]
    public string Lname { get; set; } = null!;

    [StringLength(150)]
    public string Email { get; set; } = null!;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string Role { get; set; } = null!;

    [InverseProperty("User")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [InverseProperty("User")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    [InverseProperty("User")]
    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
}

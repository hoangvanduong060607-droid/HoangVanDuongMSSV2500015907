using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VietLegacy.Models;

[Table("user")]
[Index("Username", Name = "UQ_user_Username", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    public string Password { get; set; } = null!;

    public bool IsAdmin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RegisterDay { get; set; }

    [StringLength(50)]
    public string? RecoveryCode { get; set; }

    [StringLength(20)]
    public string Phone { get; set; } = null!;

    [StringLength(50)]
    public string Username { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VietLegacy.Models;

[Table("product")]
public partial class Product
{
    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    [Column("price", TypeName = "money")]
    public decimal? Price { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("image")]
    [StringLength(1000)]
    public string? Image { get; set; }

    [Column("category")]
    [StringLength(20)]
    public string? Category { get; set; }

    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string? Sizes { get; set; }
}

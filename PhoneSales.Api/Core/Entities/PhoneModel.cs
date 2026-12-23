using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhoneSales.Api.Core.Entities;

[Table("Phones", Schema = "Sales")]
[Index(nameof(Sku), IsUnique = true)]
public class PhoneModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Column(TypeName = "varchar(30)")]
    public string Sku { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Precision(18, 2)]
    [Range(typeof(decimal), "0.01", "1000000",
        ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Range(1, 2048)]
    public int StorageGb { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public List<Attachments> Attachments { get; set; }
}
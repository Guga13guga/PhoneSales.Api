using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneSales.Api.Core.Entities
{
    [Table("Attachments", Schema = "Sales")]
    public class Attachments
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long Size { get; set; }

        [Required]
        public byte[] Data { get; set; } = Array.Empty<byte>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PhoneId { get; set; }

        [ForeignKey(nameof(PhoneId))]
        public PhoneModel? Phone { get; set; }
    }
}
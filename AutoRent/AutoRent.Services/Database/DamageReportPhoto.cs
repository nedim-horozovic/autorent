using System.ComponentModel.DataAnnotations;

namespace AutoRent.Services.Database
{
    public class DamageReportPhoto
    {
        [Key]
        public int Id { get; set; }

        public int DamageReportId { get; set; }

        public DamageReport DamageReport { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        [Required]
        public string Base64Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

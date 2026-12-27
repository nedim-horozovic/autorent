using System.ComponentModel.DataAnnotations;

namespace AutoRent.Services.Database
{
    public class TransmissionType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

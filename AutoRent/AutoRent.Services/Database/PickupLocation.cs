using System.ComponentModel.DataAnnotations;

namespace AutoRent.Services.Database
{
    public class PickupLocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        public int CityId { get; set; }

        public City City { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}

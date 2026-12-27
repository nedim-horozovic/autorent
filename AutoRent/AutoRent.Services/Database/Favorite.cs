using System.ComponentModel.DataAnnotations;

namespace AutoRent.Services.Database
{
    public class Favorite
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int VehicleId { get; set; }

        public Vehicle Vehicle { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

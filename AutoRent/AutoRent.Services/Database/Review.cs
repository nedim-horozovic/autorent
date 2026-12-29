using System.ComponentModel.DataAnnotations;

namespace AutoRent.Services.Database
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;

        public int VehicleId { get; set; }

        public Vehicle Vehicle { get; set; } = null!;

        public int Rating { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

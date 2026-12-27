using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class ReservationStatusHistory
    {
        [Key]
        public int Id { get; set; }

        public int ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;

        public ReservationStatus? FromStatus { get; set; }

        public ReservationStatus ToStatus { get; set; }

        public int ChangedByUserId { get; set; }

        public User ChangedByUser { get; set; } = null!;

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}

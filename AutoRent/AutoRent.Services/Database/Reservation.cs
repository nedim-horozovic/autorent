using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int VehicleId { get; set; }

        public Vehicle Vehicle { get; set; } = null!;

        public int PickupLocationId { get; set; }

        public PickupLocation PickupLocation { get; set; } = null!;

        public DateTime StartAt { get; set; }

        public DateTime EndAt { get; set; }

        public decimal DailyPrice { get; set; }

        public int RentalDays { get; set; }

        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ReservationStatusHistory> StatusHistory { get; set; } = new List<ReservationStatusHistory>();

        public Payment? Payment { get; set; }
    }
}

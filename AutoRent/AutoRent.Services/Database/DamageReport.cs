using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class DamageReport
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;

        public DamageReportType Type { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public DamageReportStatus Status { get; set; } = DamageReportStatus.Received;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public int? AssignedToUserId { get; set; }

        public User? AssignedToUser { get; set; }

        public ICollection<DamageReportPhoto> Photos { get; set; } = new List<DamageReportPhoto>();
    }
}

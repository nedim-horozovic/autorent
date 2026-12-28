using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;

        public decimal Amount { get; set; }

        [MaxLength(3)]
        public string Currency { get; set; } = string.Empty;

        public PaymentStatus Status { get; set; } = PaymentStatus.Created;

        [MaxLength(64)]
        public string PayPalOrderId { get; set; } = string.Empty;

        [MaxLength(64)]
        public string? PayPalCaptureId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? PaidAt { get; set; }

        public DateTime? RefundedAt { get; set; }

        public decimal? RefundAmount { get; set; }
    }
}

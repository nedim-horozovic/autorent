using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class RecommendationSignal
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public RecommendationSignalType SignalType { get; set; }

        [MaxLength(100)]
        public string? SearchText { get; set; }

        public int? CategoryId { get; set; }

        public VehicleCategory? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

using System.ComponentModel.DataAnnotations;
using AutoRent.Model;

namespace AutoRent.Services.Database
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public VehicleCategory Category { get; set; } = null!;

        public decimal DailyPrice { get; set; }

        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        public int FuelTypeId { get; set; }

        public FuelType FuelType { get; set; } = null!;

        public int TransmissionTypeId { get; set; }

        public TransmissionType TransmissionType { get; set; } = null!;

        public int? Seats { get; set; }

        public int? CapacityKg { get; set; }

        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        public int PickupLocationId { get; set; }

        public PickupLocation PickupLocation { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<VehicleImage> Images { get; set; } = new List<VehicleImage>();
    }
}

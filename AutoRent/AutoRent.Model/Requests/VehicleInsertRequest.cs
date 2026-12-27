namespace AutoRent.Model.Requests
{
    public class VehicleInsertRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal DailyPrice { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;
        public int FuelTypeId { get; set; }
        public int TransmissionTypeId { get; set; }
        public int? Seats { get; set; }
        public int? CapacityKg { get; set; }
        public string Status { get; set; } = "Available";
        public int PickupLocationId { get; set; }
    }
}

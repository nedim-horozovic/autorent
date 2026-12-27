namespace AutoRent.Model.Responses
{
    public class VehicleResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public int FuelTypeId { get; set; }
        public string FuelTypeName { get; set; } = string.Empty;
        public int TransmissionTypeId { get; set; }
        public string TransmissionTypeName { get; set; } = string.Empty;
        public int? Seats { get; set; }
        public int? CapacityKg { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PickupLocationId { get; set; }
        public string PickupLocationName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public int? PrimaryImageId { get; set; }
        public List<VehicleImageResponse> Images { get; set; } = new();
    }
}

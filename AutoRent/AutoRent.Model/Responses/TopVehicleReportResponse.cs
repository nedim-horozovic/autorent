namespace AutoRent.Model.Responses
{
    public class TopVehicleReportResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Currency { get; set; } = string.Empty;
        public List<TopVehicleItemResponse> Items { get; set; } = new();
    }

    public class TopVehicleItemResponse
    {
        public int VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public int ReservationCount { get; set; }
        public decimal Revenue { get; set; }
    }
}

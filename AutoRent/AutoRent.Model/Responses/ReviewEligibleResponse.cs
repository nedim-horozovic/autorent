namespace AutoRent.Model.Responses
{
    public class ReviewEligibleResponse
    {
        public int ReservationId { get; set; }
        public int VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public DateTime EndAt { get; set; }
    }
}

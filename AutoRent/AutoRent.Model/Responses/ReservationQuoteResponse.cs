namespace AutoRent.Model.Responses
{
    public class ReservationQuoteResponse
    {
        public int VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public int RentalDays { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}

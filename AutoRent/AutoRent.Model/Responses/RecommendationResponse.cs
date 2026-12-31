namespace AutoRent.Model.Responses
{
    public class RecommendationResponse
    {
        public int VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int? PrimaryImageId { get; set; }
        public decimal Score { get; set; }
        public string Strategy { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}

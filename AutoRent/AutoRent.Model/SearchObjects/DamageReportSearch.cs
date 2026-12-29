namespace AutoRent.Model.SearchObjects
{
    public class DamageReportSearch : BaseSearchObject
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? Type { get; set; }
        public int? UserId { get; set; }
        public int? ReservationId { get; set; }
        public int? VehicleId { get; set; }
    }
}

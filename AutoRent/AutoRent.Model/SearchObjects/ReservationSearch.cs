namespace AutoRent.Model.SearchObjects
{
    public class ReservationSearch : BaseSearchObject
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? VehicleId { get; set; }
        public int? UserId { get; set; }
    }
}

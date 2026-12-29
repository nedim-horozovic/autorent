namespace AutoRent.Model.SearchObjects
{
    public class ServiceRecordSearch : BaseSearchObject
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public int? VehicleId { get; set; }
    }
}

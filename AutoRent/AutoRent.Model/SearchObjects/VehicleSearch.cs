namespace AutoRent.Model.SearchObjects
{
    public class VehicleSearch : BaseSearchObject
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string? Status { get; set; }
        public int? PickupLocationId { get; set; }
    }
}

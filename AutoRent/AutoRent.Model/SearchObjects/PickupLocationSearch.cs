namespace AutoRent.Model.SearchObjects
{
    public class PickupLocationSearch : BaseSearchObject
    {
        public string? Name { get; set; }
        public int? CityId { get; set; }
        public bool? IsActive { get; set; }
    }
}

namespace AutoRent.Model.SearchObjects
{
    public class CitySearch : BaseSearchObject
    {
        public string? Name { get; set; }
        public int? CountryId { get; set; }
        public bool? IsActive { get; set; }
    }
}

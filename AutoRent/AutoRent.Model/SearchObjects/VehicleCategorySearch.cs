namespace AutoRent.Model.SearchObjects
{
    public class VehicleCategorySearch : BaseSearchObject
    {
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
    }
}

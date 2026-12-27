namespace AutoRent.Model.SearchObjects
{
    public class CountrySearch : BaseSearchObject
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public bool? IsActive { get; set; }
    }
}

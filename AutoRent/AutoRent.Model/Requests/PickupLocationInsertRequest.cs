namespace AutoRent.Model.Requests
{
    public class PickupLocationInsertRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CityId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

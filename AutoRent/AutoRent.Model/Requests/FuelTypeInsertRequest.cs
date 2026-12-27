namespace AutoRent.Model.Requests
{
    public class FuelTypeInsertRequest
    {
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}

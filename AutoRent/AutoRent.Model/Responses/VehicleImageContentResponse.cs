namespace AutoRent.Model.Responses
{
    public class VehicleImageContentResponse
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public string Base64Content { get; set; } = string.Empty;
    }
}

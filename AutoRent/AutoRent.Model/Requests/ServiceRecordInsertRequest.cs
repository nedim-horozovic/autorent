namespace AutoRent.Model.Requests
{
    public class ServiceRecordInsertRequest
    {
        public int VehicleId { get; set; }
        public DateTime ServiceDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}

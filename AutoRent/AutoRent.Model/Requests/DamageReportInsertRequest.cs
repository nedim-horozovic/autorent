namespace AutoRent.Model.Requests
{
    public class DamageReportInsertRequest
    {
        public int ReservationId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}

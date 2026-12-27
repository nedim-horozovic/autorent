namespace AutoRent.Model.Requests
{
    public class ReservationInsertRequest
    {
        public int VehicleId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public int? PickupLocationId { get; set; }
    }
}

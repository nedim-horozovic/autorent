namespace AutoRent.Model.SearchObjects
{
    public class ReviewSearch : BaseSearchObject
    {
        public int? UserId { get; set; }
        public int? VehicleId { get; set; }
        public int? ReservationId { get; set; }
    }
}

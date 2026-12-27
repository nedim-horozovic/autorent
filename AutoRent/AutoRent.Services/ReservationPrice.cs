namespace AutoRent.Services
{
    public static class ReservationPrice
    {
        public static int CountRentalDays(DateTime startAt, DateTime endAt)
        {
            var hours = (endAt - startAt).TotalHours;
            var days = (int)Math.Ceiling(hours / 24d);
            return days < 1 ? 1 : days;
        }

        public static decimal CalculateTotal(decimal dailyPrice, int rentalDays)
        {
            return dailyPrice * rentalDays;
        }
    }
}

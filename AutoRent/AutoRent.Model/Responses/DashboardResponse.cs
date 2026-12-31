namespace AutoRent.Model.Responses
{
    public class DashboardResponse
    {
        public int TotalVehicles { get; set; }
        public int AvailableVehicles { get; set; }
        public int ActiveReservations { get; set; }
        public int PickupsThisWeek { get; set; }
        public decimal MonthRevenue { get; set; }
        public string Currency { get; set; } = string.Empty;
        public int OpenReports { get; set; }
        public List<DashboardDayResponse> WeekDays { get; set; } = new();
        public List<DashboardAttentionResponse> AttentionItems { get; set; } = new();
    }

    public class DashboardDayResponse
    {
        public DateTime Date { get; set; }
        public string Label { get; set; } = string.Empty;
        public int ReservationCount { get; set; }
    }

    public class DashboardAttentionResponse
    {
        public string Type { get; set; } = string.Empty;
        public int Id { get; set; }
        public int? RelatedId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

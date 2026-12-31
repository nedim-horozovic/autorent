namespace AutoRent.Model.Responses
{
    public class RevenueReportResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public List<RevenueWeekResponse> Weeks { get; set; } = new();
    }

    public class RevenueWeekResponse
    {
        public string Label { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Revenue { get; set; }
    }
}

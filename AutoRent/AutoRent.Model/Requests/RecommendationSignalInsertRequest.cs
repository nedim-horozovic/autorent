namespace AutoRent.Model.Requests
{
    public class RecommendationSignalInsertRequest
    {
        public string SignalType { get; set; } = string.Empty;
        public string? SearchText { get; set; }
        public int? CategoryId { get; set; }
    }
}

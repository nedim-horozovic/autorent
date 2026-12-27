namespace AutoRent.Model.Responses
{
    public class RecommendationSignalResponse
    {
        public int Id { get; set; }
        public string SignalType { get; set; } = string.Empty;
        public string? SearchText { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

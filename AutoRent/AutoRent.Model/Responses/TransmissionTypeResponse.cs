namespace AutoRent.Model.Responses
{
    public class TransmissionTypeResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}

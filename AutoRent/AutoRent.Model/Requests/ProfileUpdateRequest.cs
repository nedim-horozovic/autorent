namespace AutoRent.Model.Requests
{
    public class ProfileUpdateRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int? CityId { get; set; }
        public string? ProfileImageBase64 { get; set; }
    }
}

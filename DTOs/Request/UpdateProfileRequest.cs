namespace BookStore.API.DTOs.Request
{
    public class UpdateProfileRequest
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; } 
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Image { get; set; }
    }
}
namespace BookStore.API.DTOs.Response
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; } 
    }
}
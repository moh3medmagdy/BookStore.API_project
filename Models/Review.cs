namespace BookStore.API.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Rate { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public string UserId { get; set; } 
        public ApplicationUser? User { get; set; }
    }
}
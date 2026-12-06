namespace BookStore.API.DTOs.Request
{
    public class BookRequest
    {
        public string Title { get; set; } 
        public string? Description { get; set; }
        public string Author { get; set; } 
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsBestSeller { get; set; }
        public decimal DiscountPercent { get; set; }
        public string? DiscountCode { get; set; }
        public DateTime? SaleEndDate { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }
        public IFormFile? Image { get; set; }
    }
}
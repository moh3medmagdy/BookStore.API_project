namespace BookStore.API.DTOs.Response
{
    public class BookResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } 
        public string? Description { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal FinalPrice { get; set; }
        public string? DiscountCode { get; set; }
        public DateTime? SaleEndDate { get; set; }
        public decimal Rate { get; set; }
        public int ReviewsCount { get; set; }
        public string Image { get; set; }
        public int Quantity { get; set; }
        public bool IsBestSeller { get; set; }
        public string? Category { get; set; }
        public string? Publisher { get; set; }
    }
}
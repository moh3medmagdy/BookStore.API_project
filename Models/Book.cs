using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } 
        public string? Description { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }

        [Precision(3, 2)]
        public decimal Rate { get; set; }

        public int ReviewsCount { get; set; }
        public string Image { get; set; } = "default.jpg";
        public int Quantity { get; set; }
        public bool IsBestSeller { get; set; }

      
        [Precision(5, 2)]
        public decimal DiscountPercent { get; set; }
        public string? DiscountCode { get; set; }
        public DateTime? SaleEndDate { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }

        public List<Review> Reviews { get; set; } = new();
    }
}
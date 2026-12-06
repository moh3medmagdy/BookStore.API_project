using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Models
{
    public enum OrderStatus
    {
        Pending ,Paid, Shipped, Delivered,Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Precision(18, 2)]
        public decimal TotalPrice { get; set; }

        public string? ShippingAddress { get; set; }

        public string UserId { get; set; } 
        public ApplicationUser? User { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
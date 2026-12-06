namespace BookStore.API.DTOs.Response
{
 

    public class OrderResponse
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } 
        public decimal TotalPrice { get; set; }
        public string? ShippingAddress { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
    }
}
namespace BookStore.API.DTOs.Request
{
    public class CartItemRequest
    {
        public int BookId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
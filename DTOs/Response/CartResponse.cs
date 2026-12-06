namespace BookStore.API.DTOs.Response
{
  

    public class CartResponse
    {
        public List<CartItemResponse> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
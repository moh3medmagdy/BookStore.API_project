namespace BookStore.API.DTOs.Response
{
    public class CartItemResponse
    {
        public int BookId { get; set; }
        public string Title { get; set; } 
        public string Author { get; set; } 
        public string Image { get; set; } 
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}

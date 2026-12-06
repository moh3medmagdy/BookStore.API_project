namespace BookStore.API.DTOs.Request
{
    public class CheckoutRequest
    {
        public string ShippingAddress { get; set; }
        public string? DiscountCode { get; set; }
    }
}
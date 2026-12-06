namespace BookStore.API.DTOs.Request
{
    public class CreateDiscountCodeRequest
    {
        public string Code { get; set; } 
        public decimal DiscountPercent { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
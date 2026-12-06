namespace BookStore.API.DTOs.Response
{
    public class DiscountCodeResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } 
        public decimal DiscountPercent { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }
}
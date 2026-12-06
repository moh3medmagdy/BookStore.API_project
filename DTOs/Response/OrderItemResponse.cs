namespace BookStore.API.DTOs.Response
{
    public class OrderItemResponse
    {
       
            public int BookId { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Image { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }


namespace BookStore.API.DTOs.Request
{
    public class BookFilterRequest
    {
        public string? Search { get; set; }
        public List<int>? CategoryIds { get; set; }
        public List<int>? PublisherIds { get; set; }
        public List<int>? Years { get; set; }
        public string? SortBy { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
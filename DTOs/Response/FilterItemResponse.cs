namespace BookStore.API.DTOs.Response
{
    public class FilterItemResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BooksCount { get; set; }
    }
}
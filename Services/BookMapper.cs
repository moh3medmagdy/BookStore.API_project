using BookStore.API.DTOs.Response;
using BookStore.API.Models;

namespace BookStore.API.Services
{
    public static class BookMapper
    {
        public static BookResponse ToResponse(this Book b, HttpRequest request)
        {
            var image = b.Image.StartsWith("http")
                ? b.Image
                : $"{request.Scheme}://{request.Host}/images/{b.Image}";

            return new BookResponse
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                Author = b.Author,
                PublishYear = b.PublishYear,
                Price = b.Price,
                DiscountPercent = b.DiscountPercent,
                FinalPrice = Math.Round(b.Price - (b.Price * b.DiscountPercent / 100), 2),
                DiscountCode = b.DiscountCode,
                SaleEndDate = b.SaleEndDate,
                Rate = b.Rate,
                ReviewsCount = b.ReviewsCount,
                Image = image,
                Quantity = b.Quantity,
                IsBestSeller = b.IsBestSeller,
                Category = b.Category?.Name,
                Publisher = b.Publisher?.Name
            };
        }
    }
}
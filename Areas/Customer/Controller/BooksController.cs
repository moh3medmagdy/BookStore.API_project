using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class BooksController(ApplicationDbContext context) : ControllerBase
    {
        private IQueryable<Models.Book> BooksQuery =>
            context.Books.Include(b => b.Category).Include(b => b.Publisher);

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BookFilterRequest filter)
        {
            var query = BooksQuery.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(b => b.Title.Contains(filter.Search) || b.Author.Contains(filter.Search));

            if (filter.CategoryIds is { Count: > 0 })
                query = query.Where(b => filter.CategoryIds.Contains(b.CategoryId));

            if (filter.PublisherIds is { Count: > 0 })
                query = query.Where(b => filter.PublisherIds.Contains(b.PublisherId));

            if (filter.Years is { Count: > 0 })
                query = query.Where(b => filter.Years.Contains(b.PublishYear));

            query = filter.SortBy switch
            {
                "priceAsc" => query.OrderBy(b => b.Price),
                "priceDesc" => query.OrderByDescending(b => b.Price),
                "rate" => query.OrderByDescending(b => b.Rate),
                "newest" => query.OrderByDescending(b => b.PublishYear),
                _ => query.OrderBy(b => b.Id)
            };

            var page = Math.Max(filter.Page, 1);
            var pageSize = Math.Clamp(filter.PageSize, 1, 50);

            var total = await query.CountAsync();
            var books = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new ApiResponse<PagedResponse<BookResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = new PagedResponse<BookResponse>
                {
                    Items = books.Select(b => b.ToResponse(Request)).ToList(),
                    TotalCount = total,
                    Page = page,
                    PageSize = pageSize
                }
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await BooksQuery.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not found" });

            return Ok(new ApiResponse<BookResponse>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = book.ToResponse(Request)
            });
        }

        [HttpGet("BestSellers")]
        public async Task<IActionResult> BestSellers()
        {
            var books = await BooksQuery.Where(b => b.IsBestSeller).Take(8).ToListAsync();
            return Ok(Wrap(books));
        }

        [HttpGet("Recommended")]
        public async Task<IActionResult> Recommended()
        {
            var books = await BooksQuery.OrderByDescending(b => b.Rate).Take(4).ToListAsync();
            return Ok(Wrap(books));
        }

        [HttpGet("FlashSale")]
        public async Task<IActionResult> FlashSale()
        {
            var books = await BooksQuery
                .Where(b => b.DiscountPercent > 0 && b.SaleEndDate > DateTime.UtcNow)
                .OrderBy(b => b.SaleEndDate)
                .Take(3)
                .ToListAsync();
            return Ok(Wrap(books));
        }

        private ApiResponse<List<BookResponse>> Wrap(List<Models.Book> books) => new()
        {
            IsSuccess = true,
            Message = "data returned Successfully",
            Data = books.Select(b => b.ToResponse(Request)).ToList()
        };
    }
}
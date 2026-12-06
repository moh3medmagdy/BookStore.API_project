using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using BookStore.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookStore.API.Areas.Customer.Controller
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController(ApplicationDbContext context) : ControllerBase
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task<List<BookResponse>> BuildWishlistAsync()
        {
            var books = await context.WishlistItems
                .Where(w => w.UserId == UserId)
                .Select(w => w.Book!)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .ToListAsync();

            return books.Select(b => b.ToResponse(Request)).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new ApiResponse<List<BookResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = await BuildWishlistAsync()
            });
        }

        [HttpGet("Count")]
        public async Task<IActionResult> Count()
        {
            var count = await context.WishlistItems.CountAsync(w => w.UserId == UserId);
            return Ok(new ApiResponse<int> { IsSuccess = true, Message = "data returned Successfully", Data = count });
        }

        [HttpPost("{bookId:int}")]
        public async Task<IActionResult> Add(int bookId)
        {
            if (!await context.Books.AnyAsync(b => b.Id == bookId))
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not found" });

            var exists = await context.WishlistItems
                .AnyAsync(w => w.UserId == UserId && w.BookId == bookId);

            if (!exists)
            {
                context.WishlistItems.Add(new WishlistItem { UserId = UserId, BookId = bookId });
                await context.SaveChangesAsync();
            }

            return Ok(new ApiResponse<List<BookResponse>>
            {
                IsSuccess = true,
                Message = "Added to wishlist",
                Data = await BuildWishlistAsync()
            });
        }

        [HttpDelete("{bookId:int}")]
        public async Task<IActionResult> Remove(int bookId)
        {
            var item = await context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == UserId && w.BookId == bookId);

            if (item is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not in wishlist" });

            context.WishlistItems.Remove(item);
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<List<BookResponse>>
            {
                IsSuccess = true,
                Message = "Removed from wishlist",
                Data = await BuildWishlistAsync()
            });
        }
    }
}
using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Request;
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
    public class CartController(ApplicationDbContext context) : ControllerBase
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task<CartResponse> BuildCartAsync()
        {
            var items = await context.CartItems
                .Include(c => c.Book)
                .Where(c => c.UserId == UserId)
                .ToListAsync();

            var list = items.Select(c =>
            {
                var book = c.Book!.ToResponse(Request);
                return new CartItemResponse
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Image = book.Image,
                    UnitPrice = book.FinalPrice,
                    Quantity = c.Quantity,
                    AvailableQuantity = book.Quantity,
                    LineTotal = book.FinalPrice * c.Quantity
                };
            }).ToList();

            return new CartResponse
            {
                Items = list,
                TotalItems = list.Sum(i => i.Quantity),
                TotalPrice = list.Sum(i => i.LineTotal)
            };
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new ApiResponse<CartResponse>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = await BuildCartAsync()
            });
        }

        [HttpGet("Count")]
        public async Task<IActionResult> Count()
        {
            var count = await context.CartItems
                .Where(c => c.UserId == UserId)
                .SumAsync(c => (int?)c.Quantity) ?? 0;

            return Ok(new ApiResponse<int> { IsSuccess = true, Message = "data returned Successfully", Data = count });
        }

        [HttpPost]
        public async Task<IActionResult> Add(CartItemRequest request)
        {
            if (request.Quantity < 1)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Quantity must be at least 1" });

            var book = await context.Books.FindAsync(request.BookId);
            if (book is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not found" });

            var item = await context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == request.BookId);

            var newQuantity = (item?.Quantity ?? 0) + request.Quantity;
            if (newQuantity > book.Quantity)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = $"Only {book.Quantity} left in stock" });

            if (item is null)
                context.CartItems.Add(new CartItem { UserId = UserId, BookId = request.BookId, Quantity = request.Quantity });
            else
                item.Quantity = newQuantity;

            await context.SaveChangesAsync();

            return Ok(new ApiResponse<CartResponse>
            {
                IsSuccess = true,
                Message = "Added to cart",
                Data = await BuildCartAsync()
            });
        }

        [HttpPut("{bookId:int}")]
        public async Task<IActionResult> UpdateQuantity(int bookId, UpdateCartRequest request)
        {
            var item = await context.CartItems.Include(c => c.Book)
                .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == bookId);

            if (item is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Item not in cart" });

            if (request.Quantity < 1)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Quantity must be at least 1" });

            if (request.Quantity > item.Book!.Quantity)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = $"Only {item.Book.Quantity} left in stock" });

            item.Quantity = request.Quantity;
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<CartResponse>
            {
                IsSuccess = true,
                Message = "Cart updated",
                Data = await BuildCartAsync()
            });
        }

        [HttpDelete("{bookId:int}")]
        public async Task<IActionResult> Remove(int bookId)
        {
            var item = await context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == bookId);

            if (item is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Item not in cart" });

            context.CartItems.Remove(item);
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<CartResponse>
            {
                IsSuccess = true,
                Message = "Removed from cart",
                Data = await BuildCartAsync()
            });
        }

        [HttpDelete("Clear")]
        public async Task<IActionResult> Clear()
        {
            await context.CartItems.Where(c => c.UserId == UserId).ExecuteDeleteAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true, Message = "Cart cleared" });
        }
    }
}
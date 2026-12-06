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

namespace BookStore.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController(ApplicationDbContext context) : ControllerBase
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private OrderResponse Map(Order o) => new()
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status.ToString(),
            TotalPrice = o.TotalPrice,
            ShippingAddress = o.ShippingAddress,
            Items = o.Items.Select(i => new OrderItemResponse
            {
                BookId = i.BookId,
                Title = i.Book!.Title,
                Image = i.Book.ToResponse(Request).Image,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.UnitPrice * i.Quantity
            }).ToList()
        };

        // Checkout: بيحوّل السلة لطلب
        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ShippingAddress))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Shipping address is required" });

            var cart = await context.CartItems
                .Include(c => c.Book)
                .Where(c => c.UserId == UserId)
                .ToListAsync();

            if (cart.Count == 0)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Cart is empty" });

            foreach (var c in cart)
            {
                if (c.Quantity > c.Book!.Quantity)
                    return BadRequest(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        Message = $"Not enough stock for '{c.Book.Title}' (only {c.Book.Quantity} left)"
                    });
            }

            decimal subtotal = 0;
            var order = new Order
            {
                UserId = UserId,
                ShippingAddress = request.ShippingAddress,
                Status = OrderStatus.Pending
            };

            foreach (var c in cart)
            {
                var book = c.Book!;
                var unitPrice = Math.Round(book.Price - (book.Price * book.DiscountPercent / 100), 2);
                var lineTotal = unitPrice * c.Quantity;

                order.Items.Add(new OrderItem
                {
                    BookId = book.Id,
                    Book = book,
                    Quantity = c.Quantity,
                    UnitPrice = unitPrice
                });

                subtotal += lineTotal;
                book.Quantity -= c.Quantity;
            }

            decimal finalTotal = subtotal;

            if (!string.IsNullOrWhiteSpace(request.DiscountCode))
            {
                var codeInput = request.DiscountCode.Trim().ToUpper();

                var discount = await context.DiscountCodes
                    .FirstOrDefaultAsync(d => d.Code.ToUpper() == codeInput);

                if (discount is null)
                    return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Invalid discount code" });

                if (!discount.IsActive)
                    return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Discount code is inactive" });

                if (discount.ExpiryDate < DateTime.UtcNow)
                    return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Discount code has expired" });

                var discountAmount = Math.Round(subtotal * (discount.DiscountPercent / 100m), 2);
                finalTotal = Math.Max(0, subtotal - discountAmount);
            }

            order.TotalPrice = finalTotal;

            context.Orders.Add(order);
            context.CartItems.RemoveRange(cart);
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<OrderResponse>
            {
                IsSuccess = true,
                Message = "Order created successfully",
                Data = Map(order)
            });
        }

        // تاريخ الطلبات
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Book)
                .Where(o => o.UserId == UserId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(new ApiResponse<List<OrderResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = orders.Select(Map).ToList()
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId);

            if (order is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Order not found" });

            return Ok(new ApiResponse<OrderResponse>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = Map(order)
            });
        }
    }
}
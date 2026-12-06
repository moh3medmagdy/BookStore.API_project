using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using BookStore.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminBooksController(ApplicationDbContext context, IWebHostEnvironment env) : ControllerBase
    {
        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file is null || file.Length == 0) return null;

            var folder = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "images");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return fileName;
        }

        private async Task<string?> ValidateAsync(BookRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.Title) || string.IsNullOrWhiteSpace(r.Author))
                return "Title and Author are required";
            if (r.Price <= 0) return "Price must be greater than 0";
            if (r.DiscountPercent is < 0 or > 100) return "DiscountPercent must be between 0 and 100";
            if (!await context.Categories.AnyAsync(c => c.Id == r.CategoryId)) return "Category not found";
            if (!await context.Publishers.AnyAsync(p => p.Id == r.PublisherId)) return "Publisher not found";
            return null;
        }

        private static void Apply(Book book, BookRequest r)
        {
            book.Title = r.Title;
            book.Description = r.Description;
            book.Author = r.Author;
            book.PublishYear = r.PublishYear;
            book.Price = r.Price;
            book.Quantity = r.Quantity;
            book.IsBestSeller = r.IsBestSeller;
            book.DiscountPercent = r.DiscountPercent;
            book.DiscountCode = r.DiscountCode;
            book.SaleEndDate = r.SaleEndDate;
            book.CategoryId = r.CategoryId;
            book.PublisherId = r.PublisherId;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] BookRequest request)
        {
            var error = await ValidateAsync(request);
            if (error is not null)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = error });

            var book = new Book();
            Apply(book, request);
            book.Image = await SaveImageAsync(request.Image) ?? "default.jpg";

            context.Books.Add(book);
            await context.SaveChangesAsync();

            await context.Entry(book).Reference(b => b.Category).LoadAsync();
            await context.Entry(book).Reference(b => b.Publisher).LoadAsync();

            return Ok(new ApiResponse<BookResponse>
            {
                IsSuccess = true,
                Message = "Book created",
                Data = book.ToResponse(Request)
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] BookRequest request)
        {
            var book = await context.Books.FindAsync(id);
            if (book is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not found" });

            var error = await ValidateAsync(request);
            if (error is not null)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = error });

            Apply(book, request);
            var newImage = await SaveImageAsync(request.Image);
            if (newImage is not null) book.Image = newImage;

            await context.SaveChangesAsync();

            await context.Entry(book).Reference(b => b.Category).LoadAsync();
            await context.Entry(book).Reference(b => b.Publisher).LoadAsync();

            return Ok(new ApiResponse<BookResponse>
            {
                IsSuccess = true,
                Message = "Book updated",
                Data = book.ToResponse(Request)
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await context.Books.FindAsync(id);
            if (book is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Book not found" });

            if (await context.OrderItems.AnyAsync(o => o.BookId == id))
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Cannot delete a book that exists in previous orders"
                });

            context.Books.Remove(book);
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true, Message = "Book deleted" });
        }
    }
}
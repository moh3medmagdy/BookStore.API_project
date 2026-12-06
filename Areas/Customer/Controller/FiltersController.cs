using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Areas.Customer.Controller
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class FiltersController(ApplicationDbContext context) : ControllerBase
    {
        [HttpGet("Categories")]
        public async Task<IActionResult> Categories()
        {
            var data = await context.Categories
                .Select(c => new FilterItemResponse { Id = c.Id, Name = c.Name, BooksCount = c.Books.Count })
                .ToListAsync();

            return Ok(new ApiResponse<List<FilterItemResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = data
            });
        }

        [HttpGet("Publishers")]
        public async Task<IActionResult> Publishers()
        {
            var data = await context.Publishers
                .Select(p => new FilterItemResponse { Id = p.Id, Name = p.Name, BooksCount = p.Books.Count })
                .ToListAsync();

            return Ok(new ApiResponse<List<FilterItemResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = data
            });
        }

        [HttpGet("Years")]
        public async Task<IActionResult> Years()
        {
            var data = await context.Books
                .Select(b => b.PublishYear).Distinct().OrderByDescending(y => y).ToListAsync();

            return Ok(new ApiResponse<List<int>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = data
            });
        }
    }
}
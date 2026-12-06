
using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.CategoryDTOs;
using BookStore.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryResponseDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    BooksCount = c.Books.Count
                })
                .ToListAsync();

            return Ok(categories);
        }

       
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponseDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    BooksCount = c.Books.Count
                })
                .FirstOrDefaultAsync();

            if (category == null)
                return NotFound(new
                {
                    message = "Category not found."
                });

            return Ok(category);
        }

      
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            CategoryRequestDTO dto)
        {
            var name = dto.Name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (exists)
                return Conflict(new
                {
                    message = "Category already exists."
                });

            var category = new Category
            {
                Name = name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var response = new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                BooksCount = 0
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                response);
        }

      
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id, CategoryRequestDTO dto)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
                return NotFound(new
                {
                    message = "Category not found."
                });

            var name = dto.Name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c =>
                    c.Id != id &&
                    c.Name.ToLower() == name.ToLower());

            if (exists)
                return Conflict(new
                {
                    message = "Another category has this name."
                });

            category.Name = name;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category updated successfully."
            });
        }

        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new
                {
                    message = "Category not found."
                });

            if (category.Books.Any())
                return Conflict(new
                {
                    message = "Cannot delete category because it has books."
                });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category deleted successfully."
            });
        }
    }
}

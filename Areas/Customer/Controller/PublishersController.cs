
using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.PublisherDTOs;
using BookStore.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PublishersController(ApplicationDbContext context)
        {
            _context = context;
        }

      
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var publishers = await _context.Publishers
                .Select(p => new PublisherResponseDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    BooksCount = p.Books.Count
                })
                .ToListAsync();

            return Ok(publishers);
        }

       
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var publisher = await _context.Publishers
                .Where(p => p.Id == id)
                .Select(p => new PublisherResponseDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    BooksCount = p.Books.Count
                })
                .FirstOrDefaultAsync();

            if (publisher == null)
                return NotFound(new
                {
                    message = "Publisher not found."
                });

            return Ok(publisher);
        }

      
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            PublisherRequestDTO dto)
        {
            var name = dto.Name.Trim();

            var exists = await _context.Publishers
                .AnyAsync(p => p.Name.ToLower() == name.ToLower());

            if (exists)
                return Conflict(new
                {
                    message = "Publisher already exists."
                });

            var publisher = new Publisher
            {
                Name = name
            };

            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();

            var response = new PublisherResponseDTO
            {
                Id = publisher.Id,
                Name = publisher.Name,
                BooksCount = 0
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = publisher.Id },
                response);
        }

       
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id, PublisherRequestDTO dto)
        {
            var publisher = await _context.Publishers
                .FindAsync(id);

            if (publisher == null)
                return NotFound(new
                {
                    message = "Publisher not found."
                });

            var name = dto.Name.Trim();

            var exists = await _context.Publishers
                .AnyAsync(p =>
                    p.Id != id &&
                    p.Name.ToLower() == name.ToLower());

            if (exists)
                return Conflict(new
                {
                    message = "Another publisher has this name."
                });

            publisher.Name = name;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Publisher updated successfully."
            });
        }

     
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.Books)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publisher == null)
                return NotFound(new
                {
                    message = "Publisher not found."
                });

            if (publisher.Books.Any())
                return Conflict(new
                {
                    message = "Cannot delete publisher because it has books."
                });

            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Publisher deleted successfully."
            });
        }
    }
}

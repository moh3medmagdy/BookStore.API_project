using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Areas.Customer.Controller
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class ContactController(ApplicationDbContext context) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Send(ContactRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Name, Email and Message are required" });
            }

            context.ContactMessages.Add(new ContactMessage
            {
                Name = request.Name,
                Email = request.Email,
                Message = request.Message
            });
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true, Message = "Message sent successfully" });
        }
    }
}
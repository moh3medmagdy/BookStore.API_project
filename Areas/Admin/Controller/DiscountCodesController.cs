using BookStore.API.Constants;
using BookStore.API.Data;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Areas.Admin.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DiscountCodesController(ApplicationDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var codes = await context.DiscountCodes
                .Select(d => new DiscountCodeResponse
                {
                    Id = d.Id,
                    Code = d.Code,
                    DiscountPercent = d.DiscountPercent,
                    ExpiryDate = d.ExpiryDate,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(new ApiResponse<List<DiscountCodeResponse>>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = codes
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDiscountCodeRequest request)
        {
            var normalizedCode = request.Code.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(normalizedCode))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Discount code is required" });

            if (request.DiscountPercent <= 0 || request.DiscountPercent > 100)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Discount percent must be between 1 and 100" });

            if (request.ExpiryDate <= DateTime.UtcNow)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Expiry date must be in the future" });

            var exists = await context.DiscountCodes.AnyAsync(d => d.Code.ToUpper() == normalizedCode);
            if (exists)
                return Conflict(new ApiResponse<object> { IsSuccess = false, Message = "Discount code already exists" });

            var entity = new DiscountCode
            {
                Code = normalizedCode,
                DiscountPercent = request.DiscountPercent,
                ExpiryDate = request.ExpiryDate,
                IsActive = true
            };

            context.DiscountCodes.Add(entity);
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<DiscountCodeResponse>
            {
                IsSuccess = true,
                Message = "Discount code created successfully",
                Data = new DiscountCodeResponse
                {
                    Id = entity.Id,
                    Code = entity.Code,
                    DiscountPercent = entity.DiscountPercent,
                    ExpiryDate = entity.ExpiryDate,
                    IsActive = entity.IsActive
                }
            });
        }

        [HttpPatch("{id:int}/Toggle")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var entity = await context.DiscountCodes.FindAsync(id);
            if (entity is null)
                return NotFound(new ApiResponse<object> { IsSuccess = false, Message = "Discount code not found" });

            entity.IsActive = !entity.IsActive;
            await context.SaveChangesAsync();

            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                Message = entity.IsActive ? "Discount code activated" : "Discount code deactivated"
            });
        }
    }
}
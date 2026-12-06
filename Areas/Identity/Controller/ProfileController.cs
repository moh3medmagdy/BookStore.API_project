using BookStore.API.Constants;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Areas.Identity.Controller
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(UserManager<ApplicationUser> userManager) : ControllerBase
    {
        private static ProfileResponse Map(ApplicationUser u) => new()
        {
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email ?? string.Empty,
            PhoneNumber = u.PhoneNumber,
            Address = u.Address,
            Image = u.Image
        };

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null) return Unauthorized();

            return Ok(new ApiResponse<ProfileResponse>
            {
                IsSuccess = true,
                Message = "data returned Successfully",
                Data = Map(user)
            });
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProfileRequest request)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null) return Unauthorized();

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.Address = request.Address;
            user.Image = request.Image;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new ApiResponse<ProfileResponse>
            {
                IsSuccess = true,
                Message = "Profile updated",
                Data = Map(user)
            });
        }

        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            if (request.NewPassword != request.ConfirmNewPassword)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Passwords do not match" });

            var user = await userManager.GetUserAsync(User);
            if (user is null) return Unauthorized();

            var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new ApiResponse<object> { IsSuccess = true, Message = "Password changed" });
        }
    }
}
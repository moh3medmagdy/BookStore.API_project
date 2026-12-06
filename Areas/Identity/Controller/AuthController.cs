using BookStore.API.Constants;
using BookStore.API.DTOs.Request;
using BookStore.API.DTOs.Response;
using BookStore.API.Models;
using BookStore.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Areas.Identity.Controller
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IJwtService jwtService) : ControllerBase
    {
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Message = "Passwords do not match" });
            }

            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }

            if (!await roleManager.RoleExistsAsync("Customer"))
                await roleManager.CreateAsync(new IdentityRole("Customer"));

            await userManager.AddToRoleAsync(user, "Customer");

            return Ok(new ApiResponse<object> { IsSuccess = true, Message = "User Created Successfully" });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "invalid Email or Password"
                });
            }

            var (token, expiresAt) = await jwtService.CreateTokenAsync(user);

            return Ok(new ApiResponse<AuthResponse>
            {
                IsSuccess = true,
                Message = "Login Successfully",
                Data = new AuthResponse
                {
                    Token = token,
                    ExpiresAt = expiresAt,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email!
                }
            });
        }
    }
}
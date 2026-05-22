using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.DTOs.AuthDto;
using PetCareManagement.Application.Interfaces.Services;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthsController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthsController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register/admin")]
        public async Task<IActionResult> RegisterAdminAsync([FromForm] RegisterAdminDto dto)
        {
            try
            {
                var result = await _authService.RegisterAdminAsync(dto);
                return Ok(result);
            }   
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("register/customer")]
        public async Task<IActionResult> RegisterCustomer([FromForm] RegisterCustomerDto dto)
        {
            try
            {
                await _authService.RegisterCustomerAsync(dto);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto dto)
        {
            await _authService.ConfirmEmailAsync(dto);
            return Ok(new { message = "Email confirmed successfully. You can now log in." });
        }

        [HttpPost("register/service-provider")]
        public async Task<IActionResult> Register([FromForm] RegisterServiceProviderDto dto)
        {
            await _authService.RegisterServiceProviderAsync(dto);
            return Ok();
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var response = await _authService.LoginAsync(loginDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        //[Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();

            return Ok();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);
            return Ok(new { message = "Password reset link has been sent to your email." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);
            return Ok(new { message = "Password has been reset successfully." });
        }

        //[HttpPost("register/service-provider")]
        //public async Task<IActionResult> RegisterServiceProvider([FromForm] RegisterServiceProviderDto dto)
        //{
        //    try
        //    {
        //        var result = await _authService.RegisterServiceProviderAsync(dto);
        //        return Ok(result);
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}
    }
}

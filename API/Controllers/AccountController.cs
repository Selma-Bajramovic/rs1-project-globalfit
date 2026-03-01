using API.DTOs;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

public class AccountController(IAccountService accountService) : BaseApiController
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        try
        {
            var result = await accountService.RegisterAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("email-exists")]
    [AllowAnonymous]
    public async Task<ActionResult<bool>> EmailExists([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return BadRequest("Email is required.");
        
        var exists = await accountService.EmailExistsAsync(email);
        return Ok(exists);
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Login(LoginDto dto)
    {
        try
        {
            var result = await accountService.LoginAsync(dto);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
    
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            await accountService.LogoutAsync(userId);
        }
        return NoContent();
    }
}
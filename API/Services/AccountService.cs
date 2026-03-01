using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class AccountService(
    UserManager<AppUser> userManager,
    ITokenService tokenService) : IAccountService
{
    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            DisplayName = dto.DisplayName,
            Email = dto.Email,
            UserName = dto.Email,
            Gender = dto.Gender,
            City = dto.City,
            Country = dto.Country,
            DateOfBirth = dto.DateOfBirth
        };
        
        var result = await userManager.CreateAsync(user, dto.Password);
        
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }
        
        await userManager.AddToRoleAsync(user, "Member");
        
        return await user.ToDto(tokenService);
    }
    
    public async Task<UserDto> LoginAsync(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }
        
        user.LastActive = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        
        return await user.ToDto(tokenService);
    }
    
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await userManager.Users.AnyAsync(x => x.Email == email);
    }
    
    public async Task LogoutAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId)) return;
        
        var user = await userManager.FindByIdAsync(userId);
        if (user != null)
        {
            user.LastActive = DateTime.UtcNow;
            await userManager.UpdateAsync(user);
        }
    }
}
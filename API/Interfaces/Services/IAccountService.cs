using API.DTOs;

namespace API.Interfaces.Services;

public interface IAccountService
{
    Task<UserDto> RegisterAsync(RegisterDto dto);
    Task<UserDto> LoginAsync(LoginDto dto);
    Task<bool> EmailExistsAsync(string email);
    Task LogoutAsync(string userId);
}
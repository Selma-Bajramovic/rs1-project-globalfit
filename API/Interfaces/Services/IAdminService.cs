namespace API.Interfaces.Services;

public interface IAdminService
{
    Task<IReadOnlyList<object>> GetUsersWithRolesAsync();
    Task<IList<string>> EditRolesAsync(string userId, string roles);
}
using API.Entities;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class AdminService(UserManager<AppUser> userManager) : IAdminService
{
    public async Task<IReadOnlyList<object>> GetUsersWithRolesAsync()
    {
        var users = await userManager.Users.ToListAsync();
        var userList = new List<object>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            userList.Add(new
            {
                user.Id,
                user.DisplayName,
                user.Email,
                Roles = roles.ToList()
            });
        }

        return userList;
    }

    public async Task<IList<string>> EditRolesAsync(string userId, string roles)
    {
        if (string.IsNullOrEmpty(roles))
            throw new ArgumentException("You must select at least one role.");

        var selectedRoles = roles.Split(',').ToArray();
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            throw new KeyNotFoundException("Could not retrieve user.");

        var userRoles = await userManager.GetRolesAsync(user);

        var addResult = await userManager.AddToRolesAsync(user, selectedRoles.Except(userRoles));
        if (!addResult.Succeeded)
            throw new InvalidOperationException("Failed to add to roles.");

        var removeResult = await userManager.RemoveFromRolesAsync(user, userRoles.Except(selectedRoles));
        if (!removeResult.Succeeded)
            throw new InvalidOperationException("Failed to remove from roles.");

        return await userManager.GetRolesAsync(user);
    }
}
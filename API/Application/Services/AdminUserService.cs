using API.Domain.Constants;
using API.Middlewares;
using Microsoft.AspNetCore.Identity;

namespace API.Application.Services
{
    public interface IAdminUserService
    {
        Task<List<AdminUserSummaryDto>> GetUsersAsync();
        Task SuspendUserAsync(int userId, bool suspend);
        Task ChangeUserRoleAsync(int userId, string role);
    }

    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminUserService(UserManager<ApplicationUser> userManager) => _userManager = userManager;

        public async Task<List<AdminUserSummaryDto>> GetUsersAsync()
        {
            var users = _userManager.Users.ToList();
            var result = new List<AdminUserSummaryDto>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                result.Add(new AdminUserSummaryDto(u.Id, u.UserName!, u.Email!,
                    roles.FirstOrDefault() ?? AppRoles.Reader, u.IsSuspended, u.CreatedAt));
            }

            return result;
        }

        public async Task SuspendUserAsync(int userId, bool suspend)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new Exception("User not found.");
            user.IsSuspended = suspend;
            await _userManager.UpdateAsync(user);
        }

        public async Task ChangeUserRoleAsync(int userId, string role)
        {
            if (!AppRoles.AllRoles.Contains(role))
                throw new Exception("Invalid role.");

            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new Exception("User not found.");

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);
        }
    }
}
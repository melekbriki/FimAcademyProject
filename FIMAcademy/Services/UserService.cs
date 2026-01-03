using Microsoft.AspNetCore.Identity;
using FIMAcademy.Models;

namespace FIMAcademy.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager) { _userManager = userManager; }

        public async Task<User?> GetByIdAsync(string id) => await _userManager.FindByIdAsync(id);
        public async Task<IEnumerable<User>> GetAllAsync() => _userManager.Users.ToList();
        public async Task<bool> CreateAsync(User user, string password) { var r = await _userManager.CreateAsync(user, password); return r.Succeeded; }
        public async Task<bool> UpdateAsync(User user) { var r = await _userManager.UpdateAsync(user); return r.Succeeded; }
        public async Task<bool> DeleteAsync(string id) { var user = await _userManager.FindByIdAsync(id); if (user==null) return false; var r = await _userManager.DeleteAsync(user); return r.Succeeded; }
        public async Task<bool> AssignRoleAsync(User user, string role) { var roles = await _userManager.GetRolesAsync(user); await _userManager.RemoveFromRolesAsync(user, roles); var r = await _userManager.AddToRoleAsync(user, role); return r.Succeeded; }
    }
}

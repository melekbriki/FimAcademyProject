using FIMAcademy.Models;

namespace FIMAcademy.Services
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(string id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<bool> CreateAsync(User user, string password);
        Task<bool> UpdateAsync(User user);
        Task<bool> DeleteAsync(string id);
        Task<bool> AssignRoleAsync(User user, string role);
    }
}

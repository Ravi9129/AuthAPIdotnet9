using System.Threading.Tasks;
using AuthAPI.Models;

namespace AuthAPI.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByIdAsync(int id); // Add this method
        Task<User> CreateAsync(User user);
        Task UpdateAsync(User user);
        Task<bool> UserExistsAsync(string email);
    }
}
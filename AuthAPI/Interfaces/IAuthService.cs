using AuthAPI.DTOs.Request;
using AuthAPI.DTOs.Response;

namespace AuthAPI.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<UserResponse> GetUserByIdAsync(int id);
    }
}

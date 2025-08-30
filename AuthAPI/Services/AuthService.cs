using System;
using System.Threading.Tasks;
using AuthAPI.DTOs.Request;
using AuthAPI.DTOs.Response;
using AuthAPI.Interfaces;
using AuthAPI.Models;
using AuthAPI.Services;
using Microsoft.Extensions.Configuration;

namespace AuthAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, JwtService jwtService, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                throw new Exception("User not found");

            // Verify password (in a real application, you would use a password hasher)
            if (request.Password != user.PasswordHash) // This is just for demonstration
                throw new Exception("Invalid password");

            user.LastLogin = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            var token = _jwtService.GenerateSecurityToken(user);

            return new AuthResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(double.Parse(_configuration.GetSection("JwtConfig").GetSection("expirationInMinutes").Value))
            };
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userRepository.UserExistsAsync(request.Email);

            if (existingUser)
                throw new Exception("User already exists");

            // In a real application, you would hash the password
            var user = new User
            {
                Email = request.Email,
                PasswordHash = request.Password, // This should be hashed
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            var token = _jwtService.GenerateSecurityToken(createdUser);

            return new AuthResponse
            {
                Id = createdUser.Id,
                Email = createdUser.Email,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(double.Parse(_configuration.GetSection("JwtConfig").GetSection("expirationInMinutes").Value))
            };
        }

        public async Task<UserResponse> GetUserByIdAsync(int id)
        {
            // FIXED: Use the correct method to get user by ID
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                throw new Exception("User not found");

            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };
        }
    }
}
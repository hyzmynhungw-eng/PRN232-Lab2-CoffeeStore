using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request);
        Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request);
        Task<ServiceResult<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
        Task<ServiceResult<bool>> LogoutAsync(string refreshToken);
        Task<ServiceResult<UserModel>> GetCurrentUserAsync(string userId);
    }
}
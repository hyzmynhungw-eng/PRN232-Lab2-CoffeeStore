using AutoMapper;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232.Lab2.CoffeeStore.Repositories.Interfaces;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PRN232.Lab2.CoffeeStore.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
            _secretKey = _configuration["JwtSettings:SecretKey"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
            _issuer = _configuration["JwtSettings:Issuer"] ?? "CoffeeStoreAPI";
            _audience = _configuration["JwtSettings:Audience"] ?? "CoffeeStoreAPI";
        }

        public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var userRepo = _unitOfWork.GetRepository<User>();
                var users = await userRepo.GetAllAsync();
                var user = users.FirstOrDefault(u => u.Username.ToLower() == request.Username.ToLower());

                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return ServiceResult<AuthResponse>.ErrorResult("Invalid username or password");
                }

                if (!user.IsActive)
                {
                    return ServiceResult<AuthResponse>.ErrorResult("User account is deactivated");
                }

                var accessToken = GenerateAccessToken(user);
                var refreshToken = GenerateRefreshToken();

                var userModel = _mapper.Map<UserModel>(user);
                var authResponse = new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = DateTime.UtcNow.AddHours(24),
                    User = userModel
                };

                return ServiceResult<AuthResponse>.SuccessResult(authResponse, "Login successful");
            }
            catch (Exception ex)
            {
                return ServiceResult<AuthResponse>.ErrorResult($"Login failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var userRepo = _unitOfWork.GetRepository<User>();
                var users = await userRepo.GetAllAsync();
                
                // Check if username already exists
                if (users.Any(u => u.Username.ToLower() == request.Username.ToLower()))
                {
                    return ServiceResult<AuthResponse>.ErrorResult("Username already exists");
                }

                // Check if email already exists
                if (users.Any(u => u.Email.ToLower() == request.Email.ToLower()))
                {
                    return ServiceResult<AuthResponse>.ErrorResult("Email already exists");
                }

                // Hash password
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Create new user
                var newUser = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                    Role = "User"
                };

                userRepo.Add(newUser);
                await _unitOfWork.SaveChangesAsync();

                var accessToken = GenerateAccessToken(newUser);
                var refreshToken = GenerateRefreshToken();

                var userModel = _mapper.Map<UserModel>(newUser);
                var authResponse = new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = DateTime.UtcNow.AddHours(24),
                    User = userModel
                };

                return ServiceResult<AuthResponse>.SuccessResult(authResponse, "Registration successful");
            }
            catch (Exception ex)
            {
                return ServiceResult<AuthResponse>.ErrorResult($"Registration failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            try
            {
                // In a real implementation, you would store refresh tokens in a database
                // For now, we'll just validate the access token and generate new ones
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_secretKey);

                try
                {
                    var principal = tokenHandler.ValidateToken(request.AccessToken, new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = false, // We don't validate lifetime for refresh
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = _issuer,
                        ValidAudience = _audience,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ClockSkew = TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    var userIdClaim = principal.FindFirst("userId")?.Value;
                    if (string.IsNullOrEmpty(userIdClaim))
                    {
                        return ServiceResult<AuthResponse>.ErrorResult("Invalid token");
                    }

                    var userRepo = _unitOfWork.GetRepository<User>();
                    var user = await userRepo.GetByIdAsync(userIdClaim);
                    if (user == null || !user.IsActive)
                    {
                        return ServiceResult<AuthResponse>.ErrorResult("User not found or inactive");
                    }

                    var newAccessToken = GenerateAccessToken(user);
                    var newRefreshToken = GenerateRefreshToken();

                    var userModel = _mapper.Map<UserModel>(user);
                    var authResponse = new AuthResponse
                    {
                        AccessToken = newAccessToken,
                        RefreshToken = newRefreshToken,
                        Expires = DateTime.UtcNow.AddHours(24),
                        User = userModel
                    };

                    return ServiceResult<AuthResponse>.SuccessResult(authResponse, "Token refreshed successfully");
                }
                catch
                {
                    return ServiceResult<AuthResponse>.ErrorResult("Invalid token");
                }
            }
            catch (Exception ex)
            {
                return ServiceResult<AuthResponse>.ErrorResult($"Token refresh failed: {ex.Message}");
            }
        }

        public Task<ServiceResult<bool>> LogoutAsync(string refreshToken)
        {
            try
            {
                // In a real implementation, you would invalidate the refresh token in the database
                // For now, we'll just return success
                return Task.FromResult(ServiceResult<bool>.SuccessResult(true, "Logout successful"));
            }
            catch (Exception ex)
            {
                return Task.FromResult(ServiceResult<bool>.ErrorResult($"Logout failed: {ex.Message}"));
            }
        }

        public async Task<ServiceResult<UserModel>> GetCurrentUserAsync(string userId)
        {
            try
            {
                var userRepo = _unitOfWork.GetRepository<User>();
                var user = await userRepo.GetByIdAsync(userId);

                if (user == null)
                {
                    return ServiceResult<UserModel>.ErrorResult("User not found");
                }

                var userModel = _mapper.Map<UserModel>(user);
                return ServiceResult<UserModel>.SuccessResult(userModel);
            }
            catch (Exception ex)
            {
                return ServiceResult<UserModel>.ErrorResult($"Failed to get user: {ex.Message}");
            }
        }

        private string GenerateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("userId", user.UserId),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "User"),
                new Claim("firstName", user.FirstName ?? ""),
                new Claim("lastName", user.LastName ?? "")
            };

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            // Generate a simple refresh token for demo purposes
            return Guid.NewGuid().ToString();
        }
    }
}
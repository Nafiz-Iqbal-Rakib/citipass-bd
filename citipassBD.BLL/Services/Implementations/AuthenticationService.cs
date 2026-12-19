
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Linq;

namespace citipassBD.BLL.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthenticationService(
            IUserRepository repo,
            IPasswordHasher<User> passwordHasher,
            ITokenService tokenService,
            IConfiguration configuration)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        // 1. LOGIN
        public async Task<(
            string AccessToken,
            string RefreshToken,
            DateTime AccessTokenExpiresAt)> LoginAsync(
                string email,
                string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Email and password are required.");
            }

            email = email.Trim().ToLowerInvariant();

            var user = await _repo.GetByEmailAsync(email);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    password);

            if (verificationResult ==
                PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (user.Status != UserStatus.Active)
            {
                throw new UnauthorizedAccessException(
                    "Your account is not active.");
            }

            // Load user with roles
            user = await _repo.GetWithRolesAsync(user.Id)
                ?? throw new UnauthorizedAccessException(
                    "User account not found.");

            // Extract role names
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .ToList();

            // Generate access token
            var accessToken = _tokenService.GenerateAccessToken(
                user.Id,
                user.Email,
                roles);

            var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
                GetAccessTokenExpirationMinutes());

            // Generate refresh token
            var refreshToken = _tokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashRefreshToken(refreshToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(
                    GetRefreshTokenExpirationDays())
            };

            await _repo.AddRefreshTokenAsync(refreshTokenEntity);

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;

            _repo.Update(user);

            await _repo.SaveChangesAsync();

            return (
                accessToken,
                refreshToken,
                accessTokenExpiry
            );
        }

        // 2. REFRESH TOKEN
        public async Task<(
            string AccessToken,
            string RefreshToken,
            DateTime AccessTokenExpiresAt)> RefreshTokenAsync(
                string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new ArgumentException(
                    "Refresh token is required.");
            }

            var tokenHash =
                _tokenService.HashRefreshToken(refreshToken);

            var storedToken =
                await _repo.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null ||
                storedToken.RevokedAt != null ||
                storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            var user = await _repo.GetWithRolesAsync(
                storedToken.UserId);

            if (user == null || user.Status != UserStatus.Active)
            {
                throw new UnauthorizedAccessException(
                    "User account is not active.");
            }

            // Extract role names
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .ToList();

            // Generate new access token
            var accessToken = _tokenService.GenerateAccessToken(
                user.Id,
                user.Email,
                roles);

            var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
                GetAccessTokenExpirationMinutes());

            // Generate replacement refresh token
            var newRefreshToken =
                _tokenService.GenerateRefreshToken();

            var newTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashRefreshToken(
                    newRefreshToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(
                    GetRefreshTokenExpirationDays())
            };

            await _repo.AddRefreshTokenAsync(newTokenEntity);

            await _repo.SaveChangesAsync();

            // Revoke old refresh token
            storedToken.RevokedAt = DateTime.UtcNow;

            storedToken.ReplacedByTokenId = newTokenEntity.Id;

            await _repo.SaveChangesAsync();

            return (
                accessToken,
                newRefreshToken,
                accessTokenExpiry
            );
        }

        // 3. LOGOUT
        public async Task<bool> LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new ArgumentException(
                    "Refresh token is required.");
            }

            var tokenHash =
                _tokenService.HashRefreshToken(refreshToken);

            var storedToken =
                await _repo.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null || storedToken.RevokedAt != null)
            {
                return false;
            }

            storedToken.RevokedAt = DateTime.UtcNow;

            await _repo.SaveChangesAsync();

            return true;
        }

        // 4. CONFIGURATION
        private int GetAccessTokenExpirationMinutes()
        {
            return int.Parse(
                _configuration[
                    "Jwt:AccessTokenExpirationMinutes"] ?? "15");
        }

        private int GetRefreshTokenExpirationDays()
        {
            return int.Parse(
                _configuration[
                    "Jwt:RefreshTokenExpirationDays"] ?? "7");
        }
    }
}

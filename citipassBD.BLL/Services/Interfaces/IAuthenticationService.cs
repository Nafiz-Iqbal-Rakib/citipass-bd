
namespace citipassBD.BLL.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<(
            string AccessToken,
            string RefreshToken,
            DateTime AccessTokenExpiresAt)> LoginAsync(
                string email,
                string password);

        Task<(
            string AccessToken,
            string RefreshToken,
            DateTime AccessTokenExpiresAt)> RefreshTokenAsync(
                string refreshToken);

        Task<bool> LogoutAsync(string refreshToken);
    }
}

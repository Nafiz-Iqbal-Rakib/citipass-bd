
namespace citipassBD.BLL.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(
            long userId,
            string email,
            IEnumerable<string> roles);

        string GenerateRefreshToken();

        string HashRefreshToken(string token);
    }
}

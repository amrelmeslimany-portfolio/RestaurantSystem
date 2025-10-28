using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RestaurantSystem.Auth.API.Classes;
using RestaurantSystem.Auth.API.Model;
using RestaurantSystem.Auth.API.Repository;

namespace RestaurantSystem.Auth.API.Services
{
    public class TokenService(IWrapperRepository repositorys) : ITokenService
    {
        public async Task<TokensResponseEntity> GenerateTokens(string username, long userID, byte userTypeID)
        {
            var jwtToken = GenerateJwtToken(GenerateClaims(username, userID, userTypeID));
            var refreshToken = GenerateRefreshToken();

            // Store the refresh token in the database
            var refreshTokenExpireDate = DateTime.UtcNow.AddDays(KeyStores.REFRESH_TOKEN_EXPIRYDAYS); // Set expiration date for the refresh token

            try
            {
                if (await repositorys.Auth.StoreRefreshToken(refreshToken, refreshTokenExpireDate, userID) < 0)
                {
                    // Failed to store the refresh token
                    throw new Exception("Failed to store refresh token");
                }
                // Successfully stored the refresh token
                return new TokensResponseEntity(jwtToken, refreshToken, refreshTokenExpireDate);
            }
            catch (Exception) { throw; }
        }

        private static string GenerateJwtToken(Claim[] claims)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KeyStores.JWT_SECRET_KEY));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: KeyStores.JWT_ISSUER,
                audience: KeyStores.JWT_AUDIUENCE,
                claims,
                expires: DateTime.UtcNow.AddMinutes(KeyStores.JWT_EXPAIRE_MINUTES),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static Claim[] GenerateClaims(string username, long userID, byte userTypeID)
        {
            return
            [
                    new Claim(ClaimTypes.Email, username),
                    new Claim(ClaimTypes.NameIdentifier, userID.ToString()),
                    new Claim(ClaimTypes.Role, userTypeID.ToString()),
                ];
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }
    }
}
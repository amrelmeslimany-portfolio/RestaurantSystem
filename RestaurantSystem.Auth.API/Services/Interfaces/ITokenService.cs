using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Services
{
    public interface ITokenService
    {
        public Task<TokensResponseEntity> GenerateTokens(string username, long userID, byte userTypeID);
    }
}
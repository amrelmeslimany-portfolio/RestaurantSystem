using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Repository
{
    public interface IAuthRepository
    {
        public Task<int> StoreRefreshToken(string refreshToken, DateTime expiryAt, long userID);

        public Task<List<RefreshTokenGetModel>> GetRefreshToken(long userID);
    }
}
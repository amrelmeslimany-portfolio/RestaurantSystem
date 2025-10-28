using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Auth.API.Data;
using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Repository
{
    public class AuthRepository(DBMasterContext context) : IAuthRepository
    {
        public Task<List<RefreshTokenGetModel>> GetRefreshToken(long userID)
        {
            var parameters = new List<SqlParameter>
            {
                new ("@UserID", SqlDbType.BigInt) { Value = userID }
            };

            return context.Set<RefreshTokenGetModel>()
               .FromSqlRaw("EXEC Ath_Get_RefreshToken @UserID", parameters.ToArray())
               .AsNoTracking()
               .ToListAsync();
        }

        public Task<int> StoreRefreshToken(string refreshToken, DateTime expiryAt, long userID)
        {
            var parameters = new List<SqlParameter>
            {
                new ("@UserID", SqlDbType.BigInt) { Value = userID },
                new ("@RefreshToken", SqlDbType.VarChar, 255) { Value = refreshToken },
                new ("@ExpiryAt", SqlDbType.DateTime) { Value = expiryAt }
            };

            return context.Database.ExecuteSqlRawAsync(
                "EXEC Ath_Store_RefreshToken @UserID, @RefreshToken, @ExpiryAt",
                [.. parameters]
            );
        }
    }
}
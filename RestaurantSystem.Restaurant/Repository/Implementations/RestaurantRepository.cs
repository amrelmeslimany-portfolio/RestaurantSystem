using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Restaurant.API.Data;
using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public class RestaurantRepository(DBMasterContext context) : IRestaurantRepository
    {
        public Task<List<decimal>> Create(CreateRestaurantDTO dto)
        {
            List<SqlParameter> sqlParameters = [
                    new ("@Title", SqlDbType.NVarChar, 150) { Value = dto.Title },
                    new ("@Description", SqlDbType.NVarChar) { Value = dto.Description },
                    new ("@Phone", SqlDbType.VarChar, 20) { Value = dto.Phone},
                    new ("@Latitude", SqlDbType.Decimal) { Value = dto.Latitude },
                    new ("@Longitude", SqlDbType.Decimal) { Value = dto.Longitude },
                    new ("@Address", SqlDbType.NVarChar) { Value = dto.Address },
                    new ("@CountryID", SqlDbType.SmallInt) { Value = dto.CountryID },
                    new ("@Owner", SqlDbType.BigInt) { Value = dto.OwnerID},
                    new ("@CategoryID", SqlDbType.BigInt) { Value = dto.CategoryID},
                ];
            return context.Database.SqlQueryRaw<decimal>(
                "EXEC Rst_Create_Restaurant @Title, @Description, @Phone, @Latitude, @Longitude, @Address, @CountryID, @Owner, @CategoryID",
                [.. sqlParameters])
                .ToListAsync();
        }

        public Task<List<RestaurantModel>> Get(short languageID, long restuarantID = 0)
        {
            var parameters = new[]
            {
                new SqlParameter("@LanguageID", SqlDbType.SmallInt ) {Value = languageID},
                new SqlParameter("@RestaurantID", SqlDbType.BigInt ) {Value = restuarantID }
            };

            return context.Set<RestaurantModel>()
                .FromSqlRaw("EXEC dbo.Rst_Get_Restaurants @LanguageID, @RestaurantID", [.. parameters])
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<int> Translate(TranslateRestaurantDTO dto)
        {
            List<SqlParameter> sqlParameters = [
                   new ("@RestaurantID", SqlDbType.BigInt) { Value = dto.RestaurantID},
                   new ("@Title", SqlDbType.NVarChar, 150) { Value = dto.Title },
                    new ("@Description", SqlDbType.NVarChar) { Value = dto.Description },
                    new ("@Address", SqlDbType.NVarChar) { Value = dto.Address },
                    new ("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageID},

                ];
            return context.Database.ExecuteSqlRawAsync(
                "EXEC Rst_Translate_Restaurant @RestaurantID, @Title, @Description,  @Address, @LanguageID",
                [.. sqlParameters]);
        }
    }
}
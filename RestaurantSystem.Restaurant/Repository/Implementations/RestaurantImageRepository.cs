using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Restaurant.API.Data;
using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public class RestaurantImageRepository(DBMasterContext context) : IRestaurantImageRepository
    {
        public Task<List<decimal>> Create(RestaurantImangeEntity entity)
        {
            List<SqlParameter> sqlParameters = [
                new ("@Pathname" , SqlDbType.VarChar , 100 ) { Value = entity.Pathname },
                new ("@IsThumbnail" , SqlDbType.Bit  ) { Value = entity.IsThumbnail },
                new ("@RestaurantID" , SqlDbType.BigInt ) { Value = entity.RestaurantID }
                ];

            return
               context.Database.SqlQueryRaw<decimal>(
               "EXEC Rst_Upload_Retuarant_Image @Pathname , @IsThumbnail , @RestaurantID",
               [.. sqlParameters]).ToListAsync();
        }

        public Task<List<RestaurantImageModel>> GetListByRestaurantID(long restaurantID)
        {
            List<SqlParameter> sqlParameters = [

                new ("@RestaurantID" , SqlDbType.BigInt ) { Value = restaurantID }
            ];

            return
               context.Set<RestaurantImageModel>()
               .FromSqlRaw("EXEC Rst_Get_Restaurant_Images @RestaurantID", [.. sqlParameters]).ToListAsync();
        }
    }
}
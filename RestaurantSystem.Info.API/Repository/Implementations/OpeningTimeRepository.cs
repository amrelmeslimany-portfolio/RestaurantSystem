using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Data;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public class OpeningTimeRepository(DBMasterContext context) : IOpeningTimeRepository
    {
        public Task<List<decimal>> Create(CreateOpeningTimeDTO request)
        {
            List<SqlParameter> parameters =
            [
                new ("@DayOfWeekID", SqlDbType.SmallInt) { Value = request.DayOfWeekID },
                new ("@RestaurentID", SqlDbType.BigInt) { Value = request.RestaurentID },
                new ("@OpenTime", SqlDbType.Time) { Value = request.OpenTime },
                new ("@CloseTime", SqlDbType.Time) { Value = request.CloseTime }
            ];
            return context.Database
                .SqlQueryRaw<decimal>("EXEC Dte_Create_OpeningDateTime @DayOfWeekID, @RestaurentID, @OpenTime, @CloseTime",
                [.. parameters]).ToListAsync();
        }

        public Task<List<OpeningTimeModel>> GetByRestaurent(long restaurentID, short languageID)
        {
            List<SqlParameter> parameters =
            [

                new ("@RestaurentID", SqlDbType.BigInt) { Value = restaurentID},
                new ("@LanguageID", SqlDbType.SmallInt) { Value = languageID},

             ];
            return context.Set<OpeningTimeModel>().FromSqlRaw("EXEC Dte_Get_OpeningTime_ByRestaurant  @RestaurentID, @LanguageID",
                [.. parameters]).ToListAsync();
        }
    }
}
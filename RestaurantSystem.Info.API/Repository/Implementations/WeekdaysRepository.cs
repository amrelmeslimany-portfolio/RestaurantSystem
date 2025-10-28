using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Data;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public class WeekdaysRepository(DBMasterContext context) : IWeekdaysRepository
    {
        public Task<List<decimal>> Create(CreateWeekdayDTO dto)
        {
            List<SqlParameter> parameters = [
                new SqlParameter("@Title", System.Data.SqlDbType.NVarChar, 100) { Value = dto.Title },
                new SqlParameter("@Brief", System.Data.SqlDbType.NVarChar , 50) { Value = dto.Brief }
                ];

            return context.Database.SqlQueryRaw<decimal>("EXEC Dte_Create_Weekdays  @Title, @Brief", [.. parameters]).ToListAsync();
        }

        public Task<List<WeekdayModel>> Get(short languageID)
        {
            List<SqlParameter> parameters = [

                new SqlParameter("@LanguageID", System.Data.SqlDbType.SmallInt , 50) { Value = languageID }
           ];

            return context.Set<WeekdayModel>()
                .FromSqlRaw("EXEC Dte_Get_Weekdays @LanguageID", [.. parameters]).ToListAsync();
        }

        public Task<int> Translate(TranslateWeekdayDTO dto)
        {
            List<SqlParameter> parameters = [
                new SqlParameter("@WeekdayID", System.Data.SqlDbType.SmallInt) { Value = dto.WeekdayID },
                new SqlParameter("@Title", System.Data.SqlDbType.NVarChar, 100) { Value = dto.Title },
                new SqlParameter("@Brief", System.Data.SqlDbType.NVarChar, 50) { Value = dto.Brief },
                new SqlParameter("@LanguageID", System.Data.SqlDbType.SmallInt) { Value = dto.LanguageID },
            ];
            return context.Database.ExecuteSqlRawAsync("EXEC Dte_Translate_Weekdays @WeekdayID, @Title, @Brief , @LanguageID", [.. parameters]);
        }
    }
}
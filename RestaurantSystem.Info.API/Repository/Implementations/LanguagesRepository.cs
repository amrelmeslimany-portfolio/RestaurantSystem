using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Data;
using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public class LanguagesRepository(DBMasterContext context) : ILanguagesRepository
    {
        public async Task AddMany(List<CreateLanguageDTO> languages)
        {
            try
            {
                using var connection = context.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Inf_Create_Languages";
                command.CommandType = CommandType.StoredProcedure;

                // Create Table-Valued Parameter
                var dt = new DataTable();
                dt.Columns.Add("Title", typeof(string));
                dt.Columns.Add("Brief", typeof(string));

                foreach (var lang in languages)
                {
                    dt.Rows.Add(lang.Title, lang.Brief);
                }

                // Add TVP Parameter
                var param = new SqlParameter("@Languages", SqlDbType.Structured)
                {
                    TypeName = "Inf_LanguageTableType",
                    Value = dt
                };

                command.Parameters.Add(param);
                await command.ExecuteNonQueryAsync();
            }
            catch
            {
                throw;
            }
        }

        public Task<int> ClearAll()
        {
            return context.Database.ExecuteSqlRawAsync("EXEC Inf_Clear_Languages");
        }

        public Task<List<LanguageModel>> GetAll(short TranslateID = 1)
        {
            List<SqlParameter> sqlParameters = [
                new ("@TranslateID" , SqlDbType.SmallInt ) {Value   = TranslateID},
                ];
            return context.Set<LanguageModel>().FromSqlRaw("EXEC Inf_Get_Languages @TranslateID", [.. sqlParameters]).ToListAsync();
        }

        public async Task<int> UpdateMany(List<UpdateLanguageDTO> languages)
        {
            try
            {
                using var connection = context.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Inf_Update_Languages";
                command.CommandType = CommandType.StoredProcedure;

                // Create Table-Valued Parameter
                var dt = new DataTable();
                dt.Columns.Add("LanguageID", typeof(short));
                dt.Columns.Add("Title", typeof(string));
                dt.Columns.Add("Brief", typeof(string));

                foreach (var lang in languages)
                {
                    dt.Rows.Add(lang.LanguageId, lang.Title, lang.Brief);
                }

                // Add TVP Parameter
                var param = new SqlParameter("@Languages", SqlDbType.Structured)
                {
                    TypeName = "Inf_LanguageTableType_Update",
                    Value = dt
                };

                command.Parameters.Add(param);

                return await command.ExecuteNonQueryAsync();
            }
            catch
            {
                throw;
            }
        }
    }
}
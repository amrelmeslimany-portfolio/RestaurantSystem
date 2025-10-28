using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Data;
using RestaurantSystem.Info.API.DTO;

namespace RestaurantSystem.Info.API.Repository
{
    public class CountriesRepository(DBMasterContext context) : ICountriesRepository
    {
        public async Task AddMany(List<CreateCountryDTO> countires)
        {
            try
            {
                using var connection = context.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Inf_Create_Countries";
                command.CommandType = CommandType.StoredProcedure;

                // Create Table-Valued Parameter
                var dt = new DataTable();
                dt.Columns.Add("Title", typeof(string));
                dt.Columns.Add("Brief", typeof(string));

                foreach (var country in countires)
                {
                    dt.Rows.Add(country.Title, country.Brief);
                }

                // Add TVP Parameter
                var param = new SqlParameter("@Countries", SqlDbType.Structured)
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
    }
}
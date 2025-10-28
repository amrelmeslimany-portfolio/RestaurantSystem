using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Restaurant.API.Data;
using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public class CategoryRepository(DBMasterContext context) : ICategoryRepository
    {
        public Task<List<decimal>> Create(string title)
        {
            var parameters = new[]
           {
                new SqlParameter("@Title", SqlDbType.NVarChar, 50) { Value = title },
            };

            return context.Database.SqlQueryRaw<decimal>(
                "EXEC Rst_Create_Category  @Title",
                [.. parameters]).ToListAsync();
        }

        public Task<List<CategoryModel>> Get(short languageID, byte responseType)
        {
            var parameters = new[]
          {
                new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value =languageID},
                new SqlParameter("@ResponseType", SqlDbType.TinyInt) { Value =responseType},
            };
            return context.Set<CategoryModel>().FromSqlRaw("EXEC Rst_GetList_Category @LanguageID, @ResponseType", [.. parameters]).ToListAsync();
        }

        public Task<int> Translate(TranslateCategoryDTO dto)
        {
            var parameters = new[]
            {
                new SqlParameter("@CategoryID", SqlDbType.BigInt) { Value = dto. CategoryID },
                new SqlParameter("@Title", SqlDbType.NVarChar, 50) { Value = dto.Title },
                new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value =dto.LanguageID}
            };

            return context.Database.ExecuteSqlRawAsync(
                "EXEC Rst_Translate_Category @CategoryID, @Title, @LanguageID",
                [.. parameters]);
        }
    }
}
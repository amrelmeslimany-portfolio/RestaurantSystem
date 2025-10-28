using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Menu.API.Data;
using RestaurantSystem.Menu.API.DTO;
using RestaurantSystem.Menu.API.Models;

namespace RestaurantSystem.Menu.API.Repository
{
    public class MenuRepository(DBMasterContext _context) : IMenuRepository
    {
        public Task<List<decimal>> CreateItemAsync(CreateItemDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@SectionRestaurantID", SqlDbType.BigInt) { Value = dto.SectionRestaurantId },
            new SqlParameter("@ItemTitle", SqlDbType.NVarChar, 250) { Value = dto.ItemTitle },
            new SqlParameter("@Image", SqlDbType.VarChar, 255) { Value = dto.Image ?? (object)DBNull.Value }
        };

            return _context.Database.SqlQueryRaw<decimal>("EXEC Mnu_Create_Item @SectionRestaurantID, @ItemTitle, @Image", parameters).ToListAsync();
        }

        public Task<List<decimal>> CreateSectionAsync(string sectionTitle, long? categoryId)
        {
            var parameters = new[]
            {
            new SqlParameter("@SectionTitle", SqlDbType.NVarChar, 100) { Value = sectionTitle },
            new SqlParameter("@CategoryID", SqlDbType.BigInt) { Value = categoryId ?? (object)DBNull.Value }
        };

            return _context.Database.SqlQueryRaw<decimal>("EXEC Mnu_Create_Section @SectionTitle, @CategoryID", parameters).ToListAsync();
        }

        public Task<List<decimal>> CreateSizeAsync(string sizeTitle, string sizeBrief)
        {
            var parameters = new[]
            {
            new SqlParameter("@SizeTitle", SqlDbType.NVarChar, 50) { Value = sizeTitle },
            new SqlParameter("@SizeBrief", SqlDbType.NVarChar, 20) { Value = sizeBrief ?? (object)DBNull.Value }
        };

            return _context.Database.SqlQueryRaw<decimal>("EXEC Mnu_Create_Size @SizeTitle, @SizeBrief", parameters).ToListAsync();
        }

        public Task<List<ItemModel>> GetItemsAsync(GetItemDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId ?? (object)DBNull.Value },
            new SqlParameter("@RestaurantID", SqlDbType.BigInt) { Value = dto.RestaurantId ?? (object)DBNull.Value },
            new SqlParameter("@SectionID", SqlDbType.BigInt) { Value = dto.SectionId ?? (object)DBNull.Value },
            new SqlParameter("@ResponseType", SqlDbType.TinyInt) { Value = dto.ResponseType ?? (object)DBNull.Value }
        };

            return _context.Set<ItemModel>().FromSqlRaw("EXEC Mnu_Get_Item @LanguageID, @RestaurantID, @SectionID, @ResponseType", parameters).ToListAsync();
        }

        public Task<List<SectionModel>> GetSectionsAsync(GetSectionDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@CategoryID", SqlDbType.BigInt) { Value = dto.CategoryId ?? (object)DBNull.Value },
            new SqlParameter("@ResponseType", SqlDbType.TinyInt) { Value = dto.ResponseType ?? (object)DBNull.Value },
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId ?? (object)DBNull.Value }
        };

            return _context.Set<SectionModel>().FromSqlRaw("EXEC Mnu_Get_Section @CategoryID, @ResponseType, @LanguageID", parameters).ToListAsync();
        }

        public Task<List<SectionRestaurantModel>> GetSectionsByRestaurantAsync(GetSectionsRestaurantDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@RestaurantID", SqlDbType.BigInt) { Value = dto.RestaurantId ?? (object)DBNull.Value },
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId ?? (object)DBNull.Value },
            new SqlParameter("@ResponseType", SqlDbType.TinyInt) { Value = dto.ResponseType ?? (object)DBNull.Value }
        };

            return _context.Set<SectionRestaurantModel>().FromSqlRaw("EXEC Mnu_Get_Section_ByRestaurant @RestaurantID, @LanguageID, @ResponseType", parameters).ToListAsync();
        }

        public Task<List<SizeModel>> GetSizesAsync(short? languageId)
        {
            var parameters = new[]
            {
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = languageId ?? (object)DBNull.Value }
        };

            return _context.Set<SizeModel>().FromSqlRaw("EXEC Mnu_Get_Size @LanguageID", parameters).ToListAsync();
        }

        public Task<List<decimal>> LinkItemSizeAsync(LinkItemSizeDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@ItemID", SqlDbType.BigInt) { Value = dto.ItemId },
            new SqlParameter("@SizeID", SqlDbType.SmallInt) { Value = dto.SizeId },
            new SqlParameter("@Price", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.Price }
        };

            return _context.Database.SqlQueryRaw<decimal>("EXEC Mnu_Link_ItemSize @ItemID, @SizeID, @Price", parameters).ToListAsync();
        }

        public Task<List<decimal>> LinkSectionRestaurantAsync(LinkSectionRestaurantDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@RestaurantID", SqlDbType.BigInt) { Value = dto.RestaurantId },
            new SqlParameter("@SectionID", SqlDbType.BigInt) { Value = dto.SectionId },
            new SqlParameter("@DisplayOrder", SqlDbType.TinyInt) { Value = dto.DisplayOrder ?? (object)DBNull.Value }
        };

            return _context.Database.SqlQueryRaw<decimal>("EXEC Mnu_Link_SectionRestaurant @RestaurantID, @SectionID, @DisplayOrder", parameters).ToListAsync();
        }

        public Task<int> TranslateItemAsync(TranslateItemDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@ItemID", SqlDbType.BigInt) { Value = dto.ItemId },
            new SqlParameter("@ItemTitle", SqlDbType.NVarChar, 250) { Value = dto.ItemTitle },
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId }
        };

            return _context.Database.ExecuteSqlRawAsync("EXEC Mnu_Translate_Item @ItemID, @ItemTitle, @LanguageID", parameters);
        }

        public Task<int> TranslateSectionAsync(TranslateSectionDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@SectionID", SqlDbType.BigInt) { Value = dto.SectionId },
            new SqlParameter("@SectionTitle", SqlDbType.NVarChar, 100) { Value = dto.SectionTitle },
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId }
        };

            return _context.Database.ExecuteSqlRawAsync("EXEC Mnu_Translate_Section @SectionID, @SectionTitle, @LanguageID", parameters);
        }

        public Task<int> TranslateSizeAsync(TranslateSizeDTO dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@SizeID", SqlDbType.SmallInt) { Value = dto.SizeId },
            new SqlParameter("@SizeTitle", SqlDbType.NVarChar, 50) { Value = dto.SizeTitle },
            new SqlParameter("@SizeBrief", SqlDbType.NVarChar, 20) { Value = dto.SizeBrief ?? (object)DBNull.Value },
            new SqlParameter("@LanguageID", SqlDbType.SmallInt) { Value = dto.LanguageId }
        };

            return _context.Database.ExecuteSqlRawAsync("EXEC Mnu_Translate_Size @SizeID, @SizeTitle, @SizeBrief, @LanguageID", parameters);
        }
    }
}
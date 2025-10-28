using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Auth.API.Data;
using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Repository
{
    public class RegisterRepository(DBMasterContext context) : IRegisterRepository
    {
        public Task<List<CountriesModel>> GetCountries(short LanguageID = 473)
        {
            List<SqlParameter> sqlParameters = [
                    new ("@LanguageID" , System.Data.SqlDbType.SmallInt) {Value = LanguageID}
            ];

            return context.Set<CountriesModel>().FromSqlRaw("EXEC Inf_GetCountries @LanguageID", [.. sqlParameters]).ToListAsync();
        }

        public Task<List<GendersModel>> GetGenders(short LanguageID = 473)
        {
            List<SqlParameter> sqlParameters = [
                  new ("@LanguageID" , System.Data.SqlDbType.SmallInt) {Value = LanguageID}
          ];

            return context.Set<GendersModel>().FromSqlRaw("EXEC Usr_GetGenders @LanguageID", [.. sqlParameters]).ToListAsync();
        }

        public Task<List<UserTypesModel>> GetUserTypes(bool IsAdmin = false)
        {
            List<SqlParameter> sqlParameters = [
         new ("@IsAdmin" , System.Data.SqlDbType.Bit) {Value = IsAdmin}
        ];

            return context.Set<UserTypesModel>().FromSqlRaw("EXEC Usr_GetUserTypes @IsAdmin", [.. sqlParameters]).ToListAsync();
        }

        public Task<int> Register(RegisterEntity entity)
        {
            List<SqlParameter> sqlParameters =
                [
                    new("@FullName", System.Data.SqlDbType.NVarChar, 150) { Value = entity.FullName },
                    new("@Username", System.Data.SqlDbType.VarChar, 255) { Value = entity.Username },
                    new("@Password", System.Data.SqlDbType.VarChar, 255) { Value = entity.Password },
                    new("@UserTypeID", System.Data.SqlDbType.TinyInt) { Value =entity. UserTypeID },
                    new("@CountryID", System.Data.SqlDbType.SmallInt) { Value =  entity.CountryID },
                    new("@GenderID", System.Data.SqlDbType.TinyInt) { Value = entity.GenderID },
                    new("@Picture", System.Data.SqlDbType.VarChar, 255) { Value =  entity.Picture  ?? (object)DBNull.Value }
                ];

            return context.Database.ExecuteSqlRawAsync("EXEC Ath_Register @FullName, @Username, @Password, @UserTypeID, @CountryID, @GenderID, @Picture", [.. sqlParameters]);
        }
    }
}
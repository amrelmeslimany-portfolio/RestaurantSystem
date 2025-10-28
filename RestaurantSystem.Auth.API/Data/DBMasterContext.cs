using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Auth.API.Model;

namespace RestaurantSystem.Auth.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Register

            modelBuilder.Entity<UserTypesModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<GendersModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<CountriesModel>(opt => opt.HasNoKey());

            #endregion Register

            #region Auth

            modelBuilder.Entity<RefreshTokenGetModel>(opt => opt.HasNoKey());

            #endregion Auth

            base.OnModelCreating(modelBuilder);
        }
    }
}
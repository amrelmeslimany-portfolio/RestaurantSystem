using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Restaurant.API.Model;
using RestaurantSystem.Restaurant.API.Models;

namespace RestaurantSystem.Restaurant.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Users

            modelBuilder.Entity<SubscribedUsersModel>(opt => opt.HasNoKey());

            #endregion Users

            #region Restaurants

            modelBuilder.Entity<RestaurantModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<RestaurantImageModel>(opt => opt.HasNoKey());

            #endregion Restaurants

            #region Categories

            modelBuilder.Entity<CategoryModel>(opt => opt.HasNoKey());

            #endregion Categories

            base.OnModelCreating(modelBuilder);
        }
    }
}
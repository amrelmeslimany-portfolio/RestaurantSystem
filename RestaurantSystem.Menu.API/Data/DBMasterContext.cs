using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Menu.API.Models;

namespace RestaurantSystem.Menu.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Menu

            //modelBuilder.Entity<CategoryModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<ItemModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<SectionModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<SectionRestaurantModel>(opt => opt.HasNoKey());
            modelBuilder.Entity<SizeModel>(opt => opt.HasNoKey());

            #endregion Menu

            base.OnModelCreating(modelBuilder);
        }
    }
}
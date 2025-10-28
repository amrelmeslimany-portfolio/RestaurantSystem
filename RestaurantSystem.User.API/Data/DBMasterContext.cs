using Microsoft.EntityFrameworkCore;
using RestaurantSystem.User.API.Model;

namespace RestaurantSystem.User.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Users

            modelBuilder.Entity<SubscribedUserModel>(opt => opt.HasNoKey());

            #endregion Users

            base.OnModelCreating(modelBuilder);
        }
    }
}
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Email

            modelBuilder.Entity<GetEmailModel>(opt => opt.HasNoKey());

            #endregion Email

            base.OnModelCreating(modelBuilder);
        }
    }
}
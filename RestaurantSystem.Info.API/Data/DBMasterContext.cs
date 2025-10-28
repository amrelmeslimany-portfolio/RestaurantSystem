using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Data
{
    public class DBMasterContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Languages

            modelBuilder.Entity<LanguageModel>(opt => opt.HasNoKey());

            #endregion Languages

            #region Weekdays

            modelBuilder.Entity<WeekdayModel>(opt => opt.HasNoKey());

            #endregion Weekdays



            #region Opening Time

            modelBuilder.Entity<OpeningTimeModel>(opt => opt.HasNoKey());

            #endregion Opening Time

            base.OnModelCreating(modelBuilder);
        }
    }
}
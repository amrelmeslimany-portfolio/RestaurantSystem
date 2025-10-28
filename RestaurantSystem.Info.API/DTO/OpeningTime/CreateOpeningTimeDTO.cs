using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Info.API.DTO
{
    public class CreateOpeningTimeDTO
    {
        [Required]
        public short DayOfWeekID { get; set; }

        [Required]
        public long RestaurentID { get; set; }

        [Required]
        public TimeSpan OpenTime { get; set; }

        [Required]
        public TimeSpan CloseTime { get; set; }
    }
}
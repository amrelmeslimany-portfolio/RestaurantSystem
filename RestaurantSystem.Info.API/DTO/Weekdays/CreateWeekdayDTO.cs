using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Info.API.DTO
{
    public class CreateWeekdayDTO
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Brief { get; set; }
    }
}
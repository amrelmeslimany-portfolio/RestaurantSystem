using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Info.API.DTO
{
    public class TranslateWeekdayDTO
    {
        [Required]
        public short WeekdayID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Brief { get; set; }

        [Required]
        public short LanguageID { get; set; }
    }
}
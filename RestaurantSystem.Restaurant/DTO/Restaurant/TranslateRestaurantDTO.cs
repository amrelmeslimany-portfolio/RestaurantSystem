using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Restaurant.API.DTO
{
    public class TranslateRestaurantDTO
    {
        [Required]
        public long RestaurantID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public short LanguageID { get; set; }
    }
}
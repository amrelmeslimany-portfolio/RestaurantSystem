using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Restaurant.API.DTO
{
    public class TranslateCategoryDTO
    {
        public long CategoryID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public short LanguageID { get; set; }
    }
}
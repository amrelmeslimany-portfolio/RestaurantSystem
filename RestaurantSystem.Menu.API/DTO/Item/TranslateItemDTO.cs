using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class TranslateItemDTO
    {
        [Required]
        public long ItemId { get; set; }

        [Required]
        [StringLength(250)]
        public string ItemTitle { get; set; }

        [Required]
        public short LanguageId { get; set; }
    }
}
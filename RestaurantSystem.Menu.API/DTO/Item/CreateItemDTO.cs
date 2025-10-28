using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class CreateItemDTO
    {
        [Required]
        public long SectionRestaurantId { get; set; }

        [Required]
        [StringLength(250)]
        public string ItemTitle { get; set; }

        [StringLength(255)]
        public string? Image { get; set; }
    }
}
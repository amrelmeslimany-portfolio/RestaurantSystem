using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class LinkSectionRestaurantDTO
    {
        [Required]
        public long RestaurantId { get; set; }

        [Required]
        public long SectionId { get; set; }

        public byte? DisplayOrder { get; set; }
    }
}
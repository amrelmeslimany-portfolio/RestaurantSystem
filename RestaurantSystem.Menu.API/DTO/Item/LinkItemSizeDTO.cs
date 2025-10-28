using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class LinkItemSizeDTO
    {
        [Required]
        public long ItemId { get; set; }

        [Required]
        public short SizeId { get; set; }

        [Required]
        [Range(0, 9999999999.99)]
        public decimal Price { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class TranslateSizeDTO
    {
        [Required]
        public short SizeId { get; set; }

        [Required]
        [StringLength(50)]
        public string SizeTitle { get; set; }

        [StringLength(20)]
        public string? SizeBrief { get; set; }

        [Required]
        public short LanguageId { get; set; }
    }
}
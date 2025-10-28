using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Menu.API.DTO
{
    public class TranslateSectionDTO
    {
        [Required]
        public long SectionId { get; set; }

        [Required]
        [StringLength(100)]
        public string SectionTitle { get; set; }

        [Required]
        public short LanguageId { get; set; }
    }
}
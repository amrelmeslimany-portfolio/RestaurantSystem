using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Info.API.DTO
{
    public class UpdateLanguageDTO
    {
        [Required]
        public short LanguageId { get; set; }

        [Required] // Makes Title mandatory
        [StringLength(80, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 80 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required] // Makes Brief mandatory
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Brief must be between 1 and 10 characters.")]
        public string Brief { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Restaurant.API.DTO
{
    public class UploadRestaurantImageDTO
    {
        [Required]
        public string ImageBase64 { get; set; }

        public bool IsThumbnail { get; set; } = false;

        [Required]
        public long RestaurantID { get; set; }
    }
}
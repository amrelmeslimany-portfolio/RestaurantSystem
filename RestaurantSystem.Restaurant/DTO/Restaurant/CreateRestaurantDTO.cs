using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Restaurant.API.DTO
{
    public class CreateRestaurantDTO
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public short CountryID { get; set; }

        [Required]
        public long OwnerID { get; set; }

        [Required]
        public long CategoryID { get; set; }
    }
}
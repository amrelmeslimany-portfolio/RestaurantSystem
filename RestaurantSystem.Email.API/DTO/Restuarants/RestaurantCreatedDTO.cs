using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Email.API.DTO
{
    public class RestaurantCreatedDTO
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }
    }
}
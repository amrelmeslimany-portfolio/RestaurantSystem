using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Auth.API.DTO
{
    public class RegisterDTO
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [Range(1, 2)]
        public byte UserTypeID { get; set; }

        [Required]
        public byte CountryID { get; set; }

        [Required]
        public byte GenderID { get; set; }

        public string? PictureBase64 { get; set; }
    }
}
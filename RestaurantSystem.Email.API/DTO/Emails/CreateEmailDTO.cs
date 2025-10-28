using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Email.API.DTO
{
    public class CreateEmailDTO
    {
        [Required]
        public long SourceUserID { get; set; }

        [Required]
        public long DestinationUserID { get; set; }

        [Required]
        public string EmailTo { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Body { get; set; }
    }
}
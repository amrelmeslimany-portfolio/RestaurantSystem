using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Restaurant.API.DTO
{
    public class SendEmailDTO(long sourceUserID, long destinationUserID, string emailTo, string subject, string body)
    {
        [Required]
        public long SourceUserID { get; set; } = sourceUserID;

        [Required]
        public long DestinationUserID { get; set; } = destinationUserID;

        [Required]
        public string EmailTo { get; set; } = emailTo;

        [Required]
        public string Subject { get; set; } = subject;

        [Required]
        public string Body { get; set; } = body;
    }
}
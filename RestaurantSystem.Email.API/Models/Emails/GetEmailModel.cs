namespace RestaurantSystem.Email.API.Models
{
    public class GetEmailModel
    {
        public long EmailID { get; set; }                    // Primary Key
        public long SourceUserID { get; set; }               // FK to Usr_User
        public long DestinationUserID { get; set; }          // FK to Usr_User
        public string? Subject { get; set; }                 // Nullable
        public string Body { get; set; } = string.Empty;     // Required
        public string EmailTo { get; set; } = string.Empty;  // Required
        public byte Status { get; set; } = 0;                // Default 0
        public string? ErrorMsg { get; set; }                // Nullable
        public DateTime? SentAt { get; set; }                // Nullable
        public DateTime CreatedAt { get; set; }
    }
}
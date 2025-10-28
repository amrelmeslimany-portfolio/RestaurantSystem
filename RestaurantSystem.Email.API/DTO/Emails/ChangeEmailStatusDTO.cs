namespace RestaurantSystem.Email.API.DTO
{
    public class ChangeEmailStatusDTO
    {
        public long EmailID { get; set; }
        public byte Status { get; set; }
        public string? ErrorMsg { get; set; }  // Optional (nullable)
    }
}
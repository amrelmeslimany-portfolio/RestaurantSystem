namespace RestaurantSystem.Restaurant.API.Models
{
    public class SubscribedUsersModel
    {
        public long UserID { get; set; }

        public string? Username { get; set; }

        public byte UserTypeID { get; set; }

        public string? FullName { get; set; }
    }
}
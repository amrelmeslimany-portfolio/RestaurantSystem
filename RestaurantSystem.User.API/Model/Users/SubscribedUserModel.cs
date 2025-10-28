namespace RestaurantSystem.User.API.Model
{
    public class SubscribedUserModel
    {
        public long UserID { get; set; }

        public string? Username { get; set; }

        public byte UserTypeID { get; set; }

        public string? FullName { get; set; }
    }
}
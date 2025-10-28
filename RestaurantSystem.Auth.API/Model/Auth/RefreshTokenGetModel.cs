namespace RestaurantSystem.Auth.API.Model
{
    public class RefreshTokenGetModel
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenDate { get; set; }
    }
}
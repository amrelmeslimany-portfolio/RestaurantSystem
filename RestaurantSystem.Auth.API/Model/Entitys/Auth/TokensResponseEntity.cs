namespace RestaurantSystem.Auth.API.Model
{
    public record TokensResponseEntity(string JwtToken, string RefreshToken, DateTime RefreshTokenExpireDate);
}
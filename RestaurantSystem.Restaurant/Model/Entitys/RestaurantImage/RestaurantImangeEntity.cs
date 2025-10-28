namespace RestaurantSystem.Restaurant.API.Model
{
    public class RestaurantImangeEntity
    {
        public string Pathname { get; set; }
        public bool IsThumbnail { get; set; } = false;
        public long RestaurantID { get; set; }
    }
}
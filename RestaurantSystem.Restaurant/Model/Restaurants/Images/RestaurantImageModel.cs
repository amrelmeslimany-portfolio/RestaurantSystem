namespace RestaurantSystem.Restaurant.API.Model
{
    public class RestaurantImageModel
    {
        public long ImageID { get; set; }
        public long RestaurantID { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsThumbnail { get; set; }
        public string ImageURL { get; set; }
    }
}
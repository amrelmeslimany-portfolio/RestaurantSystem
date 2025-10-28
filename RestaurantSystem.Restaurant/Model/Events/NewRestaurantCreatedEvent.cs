namespace RestaurantSystem.Restaurant.API.Models
{
    public class NewRestaurantCreatedEvent
    {
        public long RestaurantID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
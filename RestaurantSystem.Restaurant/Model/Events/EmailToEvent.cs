namespace RestaurantSystem.Restaurant.API.Model
{
    public class EmailToEvent
    {
        public string To { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;
    }
}
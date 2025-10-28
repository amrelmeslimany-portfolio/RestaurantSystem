namespace RestaurantSystem.Menu.API.Models
{
    public class SectionRestaurantModel
    {
        public long LinkID { get; set; }
        public long RestaurantID { get; set; }
        public long SectionID { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateAt { get; set; }
        public byte DisplayOrder { get; set; }
        public string? SectionTitle { get; set; }
    }
}
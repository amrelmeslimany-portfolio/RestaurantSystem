namespace RestaurantSystem.Menu.API.Models
{
    public class ItemModel
    {
        public long LinkID { get; set; }
        public short SizeID { get; set; }
        public long ItemID { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateAt { get; set; }
        public string? ItemTitle { get; set; }
        public string? Image { get; set; }
        public string? SizeTitle { get; set; }
        public string? SizeBrief { get; set; }
    }
}
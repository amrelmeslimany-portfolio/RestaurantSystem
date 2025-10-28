namespace RestaurantSystem.Restaurant.API.Model
{
    public class RestaurantModel
    {
        public long? RestaurantID { get; set; }
        public string? RestaurantTitle { get; set; }
        public string? Description { get; set; }
        public string RestaurantThumbnail { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; }
        public long? OwnerID { get; set; }
        public string? FullName { get; set; }
        public string Picture { get; set; } = string.Empty;
        public int LanguageID { get; set; }
        public long? CategoryID { get; set; }
        public string CategoryTitle { get; set; } = string.Empty;
        public bool CategoryIsActive { get; set; }
    }
}
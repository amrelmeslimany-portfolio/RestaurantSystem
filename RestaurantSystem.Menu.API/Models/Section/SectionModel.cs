namespace RestaurantSystem.Menu.API.Models
{
    public class SectionModel
    {
        public long? SectionID { get; set; }
        public string? SectionTitle { get; set; }
        public short LanguageID { get; set; }
        public bool IsActive { get; set; }
        public long CategoryID { get; set; }
    }
}
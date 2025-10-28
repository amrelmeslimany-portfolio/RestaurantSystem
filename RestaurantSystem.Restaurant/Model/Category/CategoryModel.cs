namespace RestaurantSystem.Restaurant.API.Model
{
    public class CategoryModel
    {
        public long CategoryID { get; set; }         // bigint
        public string? Title { get; set; }            // nvarchar(50)
        public short LanguageID { get; set; }        // smallint
        public bool IsActive { get; set; }
    }
}
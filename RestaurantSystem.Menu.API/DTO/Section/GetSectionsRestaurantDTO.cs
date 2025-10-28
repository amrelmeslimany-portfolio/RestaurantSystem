namespace RestaurantSystem.Menu.API.DTO
{
    public class GetSectionsRestaurantDTO
    {
        public long? RestaurantId { get; set; }
        public short? LanguageId { get; set; }
        public byte? ResponseType { get; set; }
    }
}
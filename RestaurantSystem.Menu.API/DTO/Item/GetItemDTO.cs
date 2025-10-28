namespace RestaurantSystem.Menu.API.DTO
{
    public class GetItemDTO
    {
        public short? LanguageId { get; set; }
        public long? RestaurantId { get; set; }
        public long? SectionId { get; set; }
        public byte? ResponseType { get; set; }
    }
}
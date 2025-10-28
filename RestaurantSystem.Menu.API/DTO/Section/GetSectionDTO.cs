namespace RestaurantSystem.Menu.API.DTO
{
    public class GetSectionDTO
    {
        public long? CategoryId { get; set; }
        public byte? ResponseType { get; set; }
        public short? LanguageId { get; set; }
    }
}
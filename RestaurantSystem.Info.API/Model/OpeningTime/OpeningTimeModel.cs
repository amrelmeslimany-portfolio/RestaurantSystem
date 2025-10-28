namespace RestaurantSystem.Info.API.Model
{
    public class OpeningTimeModel
    {
        public long OpeningDateTimeID { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
        public short DayOfWeekID { get; set; }
        public long RestaurentID { get; set; }
        public string Title { get; set; }
        public string Brief { get; set; }
        public short LanguageID { get; set; }
    }
}
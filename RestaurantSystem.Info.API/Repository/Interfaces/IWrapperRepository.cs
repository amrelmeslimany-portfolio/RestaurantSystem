namespace RestaurantSystem.Info.API.Repository
{
    public interface IWrapperRepository
    {
        public ILanguagesRepository Languages { get; }
        public ICountriesRepository Countries { get; }
        public IWeekdaysRepository Weekdays { get; }
        public IOpeningTimeRepository OpeningTimes { get; }
    }
}
using RestaurantSystem.Info.API.Data;

namespace RestaurantSystem.Info.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        private ILanguagesRepository? _languages;
        private ICountriesRepository? _countries;
        private IWeekdaysRepository? _weekdays;
        private IOpeningTimeRepository? _openingTimes;

        public ILanguagesRepository Languages
        {
            get
            {
                _languages ??= new LanguagesRepository(context);
                return _languages;
            }
        }

        public ICountriesRepository Countries
        {
            get
            {
                _countries ??= new CountriesRepository(context);
                return _countries;
            }
        }

        public IWeekdaysRepository Weekdays
        {
            get
            {
                _weekdays ??= new WeekdaysRepository(context);
                return _weekdays;
            }
        }

        public IOpeningTimeRepository OpeningTimes
        {
            get
            {
                _openingTimes ??= new OpeningTimeRepository(context);
                return _openingTimes;
            }
        }
    }
}
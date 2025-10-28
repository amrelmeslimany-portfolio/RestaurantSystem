using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public interface IWeekdaysRepository
    {
        public Task<List<WeekdayModel>> Get(short languageID);

        public Task<List<decimal>> Create(CreateWeekdayDTO dto);

        public Task<int> Translate(TranslateWeekdayDTO dto);
    }
}
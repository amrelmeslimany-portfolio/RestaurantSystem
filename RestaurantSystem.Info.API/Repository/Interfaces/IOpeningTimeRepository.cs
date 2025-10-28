using RestaurantSystem.Info.API.DTO;
using RestaurantSystem.Info.API.Model;

namespace RestaurantSystem.Info.API.Repository
{
    public interface IOpeningTimeRepository
    {
        public Task<List<decimal>> Create(CreateOpeningTimeDTO dto);

        public Task<List<OpeningTimeModel>> GetByRestaurent(long restaurentID, short languageID);
    }
}
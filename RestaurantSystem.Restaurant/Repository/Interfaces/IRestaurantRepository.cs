using RestaurantSystem.Restaurant.API.DTO;
using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public interface IRestaurantRepository
    {
        public Task<List<decimal>> Create(CreateRestaurantDTO dto);

        public Task<List<RestaurantModel>> Get(short languageID, long restuarantID = 0);

        public Task<int> Translate(TranslateRestaurantDTO dto);
    }
}
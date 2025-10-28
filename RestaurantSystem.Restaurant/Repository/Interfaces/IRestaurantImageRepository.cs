using RestaurantSystem.Restaurant.API.Model;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public interface IRestaurantImageRepository
    {
        public Task<List<decimal>> Create(RestaurantImangeEntity entity);

        public Task<List<RestaurantImageModel>> GetListByRestaurantID(long restaurantID);
    }
}
using RestaurantSystem.Restaurant.API.Data;

namespace RestaurantSystem.Restaurant.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        public IRestaurantRepository? _restaurant;
        public IRestaurantImageRepository? _restaurantImages;
        public ICategoryRepository? _categorys;

        public IRestaurantRepository Restaurant
        {
            get
            {
                _restaurant ??= new RestaurantRepository(context);
                return _restaurant;
            }
        }

        public IRestaurantImageRepository RestaurantImages
        {
            get
            {
                _restaurantImages ??= new RestaurantImageRepository(context);
                return _restaurantImages;
            }
        }

        public ICategoryRepository Categorys
        {
            get
            {
                _categorys ??= new CategoryRepository(context);
                return _categorys;
            }
        }
    }
}
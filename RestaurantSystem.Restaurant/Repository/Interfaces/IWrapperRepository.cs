namespace RestaurantSystem.Restaurant.API.Repository
{
    public interface IWrapperRepository
    {
        public IRestaurantRepository Restaurant { get; }
        public IRestaurantImageRepository RestaurantImages { get; }
        public ICategoryRepository Categorys { get; }
    }
}
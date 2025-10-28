namespace RestaurantSystem.Menu.API.Repository
{
    public interface IWrapperRepository
    {
        public IMenuRepository Menu { get; }
    }
}
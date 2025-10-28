namespace RestaurantSystem.User.API.Repository
{
    public interface IWrapperRepository
    {
        public IUserRepository Users { get; }
    }
}
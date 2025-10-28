using RestaurantSystem.User.API.Model;

namespace RestaurantSystem.User.API.Repository
{
    public interface IUserRepository
    {
        public Task<List<SubscribedUserModel>> GetSubscribed();
    }
}
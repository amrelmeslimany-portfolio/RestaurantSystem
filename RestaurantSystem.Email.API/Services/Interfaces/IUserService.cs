using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Services
{
    public interface IUserService
    {
        public Task<List<SubscribedUsersModel>> GetSubscribed();
    }
}
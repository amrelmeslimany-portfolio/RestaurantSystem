using RestaurantSystem.Restaurant.API.Models;

namespace RestaurantSystem.Restaurant.API.Services
{
    public interface IUserService
    {
        public Task<List<SubscribedUsersModel>> GetSubscribedUsers();

        //public Task NotifySubscribed(long ownerId, string subject, Func<SubscribedUsersModel, string> generateHtmlMessage);
    }
}
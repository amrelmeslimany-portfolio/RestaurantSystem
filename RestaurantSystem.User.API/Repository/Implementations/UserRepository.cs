using Microsoft.EntityFrameworkCore;
using RestaurantSystem.User.API.Data;
using RestaurantSystem.User.API.Model;

namespace RestaurantSystem.User.API.Repository
{
    public class UserRepository(DBMasterContext context) : IUserRepository
    {
        public Task<List<SubscribedUserModel>> GetSubscribed()
        {
            return context.Set<SubscribedUserModel>().FromSqlRaw("EXEC Srv_Get_SubscribedUsers_Emails").ToListAsync();
        }
    }
}
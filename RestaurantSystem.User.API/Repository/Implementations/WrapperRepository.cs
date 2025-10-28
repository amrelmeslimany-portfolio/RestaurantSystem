using RestaurantSystem.User.API.Data;

namespace RestaurantSystem.User.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        public IUserRepository? _users;

        public IUserRepository Users
        {
            get
            {
                _users ??= new UserRepository(context);
                return _users;
            }
        }
    }
}
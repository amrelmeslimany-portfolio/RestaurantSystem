using RestaurantSystem.Auth.API.Data;

namespace RestaurantSystem.Auth.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        public IRegisterRepository? _register;
        public IAuthRepository? _auth;

        public IRegisterRepository Register
        {
            get
            {
                _register ??= new RegisterRepository(context);
                return _register;
            }
        }

        public IAuthRepository Auth
        {
            get
            {
                _auth ??= new AuthRepository(context);
                return _auth;
            }
        }
    }
}
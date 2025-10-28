namespace RestaurantSystem.Auth.API.Repository
{
    public interface IWrapperRepository
    {
        public IRegisterRepository Register { get; }
        public IAuthRepository Auth { get; }
    }
}
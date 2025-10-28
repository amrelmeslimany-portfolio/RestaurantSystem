namespace RestaurantSystem.Email.API.Repository
{
    public interface IWrapperRepository
    {
        public IEmailRepository Emails { get; }
    }
}
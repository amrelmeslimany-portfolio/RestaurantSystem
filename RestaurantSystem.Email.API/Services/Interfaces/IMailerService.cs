namespace RestaurantSystem.Email.API.Services
{
    public interface IMailerService
    {
        public Task Send(string subject, string body, string to);
    }
}
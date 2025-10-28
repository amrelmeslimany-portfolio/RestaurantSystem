namespace RestaurantSystem.Restaurant.API.Services
{
    public interface IEmailService
    {
        //public Task Send(SendEmailDTO dto);
        public Task Send<T>(string routing, T item);
    }
}
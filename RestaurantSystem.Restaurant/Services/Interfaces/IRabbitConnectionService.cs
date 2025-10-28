using RabbitMQ.Client;

namespace RestaurantSystem.Restaurant.API.Services
{
    public interface IRabbitConnectionService
    {
        public IConnection? GetConnection();

        public Task<IChannel?> CreateChannel();
    }
}
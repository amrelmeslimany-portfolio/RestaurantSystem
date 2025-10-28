using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RestaurantSystem.Restaurant.API.Classes;

namespace RestaurantSystem.Restaurant.API.Services
{
    public class RabbitConnectionService : IRabbitConnectionService, IDisposable
    {
        private readonly RabbitMQSettings _rabbitMQSettings;
        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitConnectionService(IOptions<RabbitMQSettings> rabbitMQSettings)
        {
            _rabbitMQSettings = rabbitMQSettings.Value;
            CreateConnection().Wait();
        }

        public IConnection? GetConnection()
        {
            return _connection;
        }

        public async Task<IChannel?> CreateChannel()
        {
            if (_channel == null || !_channel.IsOpen)
            {
                _channel = await _connection.CreateChannelAsync();
            }
            return _channel;
        }

        private async Task CreateConnection()
        {
            var factory = new ConnectionFactory
            {
                HostName = _rabbitMQSettings.HostName,
                UserName = _rabbitMQSettings.UserName,
                Password = _rabbitMQSettings.Password
            };
            _connection = await factory.CreateConnectionAsync();
        }

        public void Dispose()

        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
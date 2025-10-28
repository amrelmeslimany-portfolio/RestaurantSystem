using System.Text.Json;
using RabbitMQ.Client;

namespace RestaurantSystem.Restaurant.API.Services
{
    public class EmailService(IRabbitConnectionService rabbit) : IEmailService
    {
        public async Task Send<T>(string routing, T item)
        {
            var channel = await rabbit.CreateChannel() ?? throw new Exception("Not created channel");

            await channel.ExchangeDeclareAsync("emails", ExchangeType.Topic, durable: true, autoDelete: false);

            var body = JsonSerializer.SerializeToUtf8Bytes<T>(item);

            await channel.BasicPublishAsync("emails", routing, body);
        }
    }
}
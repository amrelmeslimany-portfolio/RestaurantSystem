using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RestaurantSystem.Email.API.Classes;
using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Services
{
    public class EmailBackgroundService(IServiceProvider serviceProvider) : BackgroundService
    {
        private IConnection _connection;
        private IModel _channel;

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            var factory = new ConnectionFactory { HostName = "127.0.0.1", UserName = "guest", Password = "guest", DispatchConsumersAsync = true };

            // ✅ Create ONCE
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare("emails", ExchangeType.Topic, true);
            _channel.QueueDeclare("email.queue", true, false, false);

            _channel.QueueBind("email.queue", "emails", "restaurant.#");

            return base.StartAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    // ✅ Do NOT create connection here
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                    using var scope = serviceProvider.CreateScope();
                    var mailer = scope.ServiceProvider.GetRequiredService<IMailerService>();
                    var userService = scope.ServiceProvider.GetService<IUserService>();
                    var subscribedUsers = await userService.GetSubscribed();

                    switch (ea.RoutingKey)
                    {
                        case "restaurant.create":
                            // Deserialize the message and send the email
                            var emailDto = JsonSerializer.Deserialize<NewRestaurantCreatedEvent>(message);
                            foreach (var user in subscribedUsers)
                            {
                                var emailBody = HTMLEmails.NewRestaurant(user.FullName, emailDto);
                                await mailer.Send("New Restaurant Luanch", emailBody, user.Username);
                            }

                            break;

                        default:
                            Console.WriteLine($"Unknown routing key: {ea.RoutingKey}");
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            };

            _channel.BasicConsume("email.queue", autoAck: true, consumer);
            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel.Close();
            _connection.Close();
            base.Dispose();
            GC.SuppressFinalize(this); // Ensures that the finalizer is not called for this object
        }
    }
}
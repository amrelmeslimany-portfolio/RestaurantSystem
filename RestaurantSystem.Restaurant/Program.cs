using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Restaurant.API.Classes;
using RestaurantSystem.Restaurant.API.Data;
using RestaurantSystem.Restaurant.API.Extensions;
using RestaurantSystem.Restaurant.API.Repository;
using RestaurantSystem.Restaurant.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection(nameof(RabbitMQSettings)));

builder.Services.AddDbContext<DBMasterContext>(conf => conf.UseSqlServer(builder.Configuration.GetConnectionString("MasterDb")));

builder.Services.AddHttpClient("UserClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Services:User:URL"));
});

builder.Services.AddHttpClient("EmailClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Services:Email:URL"));
});

builder.Services.AddRateLimitIp();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IRabbitConnectionService, RabbitConnectionService>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<IFileService, FileService>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddTransient<IWrapperRepository, WrapperRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
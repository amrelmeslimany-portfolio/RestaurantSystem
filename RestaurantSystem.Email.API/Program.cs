using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Email.API.Classes;
using RestaurantSystem.Email.API.Data;
using RestaurantSystem.Email.API.Repository;
using RestaurantSystem.Email.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SMTPSettings>(builder.Configuration.GetSection(nameof(SMTPSettings)));
builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection(nameof(RabbitMQSettings)));

builder.Services.AddHttpClient("UserClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Services:User:URL"));
});

builder.Services.AddDbContext<DBMasterContext>(conf => conf.UseSqlServer(builder.Configuration.GetConnectionString("MasterDb")));

// Add services to the container.
builder.Services.AddHostedService<EmailBackgroundService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMailerService, MailerService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IWrapperRepository, WrapperRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
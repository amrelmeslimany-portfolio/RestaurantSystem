using AspNetCoreRateLimit;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Info.API.Classes;
using RestaurantSystem.Info.API.Data;
using RestaurantSystem.Info.API.Extensions;
using RestaurantSystem.Info.API.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.ApplyRateLimit(builder.Configuration); // Apply rate limiting

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DBMasterContext>(conf => conf.UseSqlServer(builder.Configuration.GetConnectionString("MasterDb")));

builder.Services.AddCustomServices();
builder.Services.AddTransient<IWrapperRepository, WrapperRepository>();

var app = builder.Build();

app.UseIpRateLimiting();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
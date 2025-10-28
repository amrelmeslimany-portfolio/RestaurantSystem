using RestaurantSystem.Restaurant.API.Services;

namespace RestaurantSystem.Restaurant.API.Classes
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services)
        {
            services.AddSingleton<IFileService, FileService>();
            return services;
        }
    }
}
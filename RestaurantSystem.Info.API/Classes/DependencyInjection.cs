using RestaurantSystem.Info.API.Services;

namespace RestaurantSystem.Info.API.Classes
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
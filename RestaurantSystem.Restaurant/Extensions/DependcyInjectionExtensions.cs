namespace RestaurantSystem.Restaurant.API.Extensions
{
    public static class DependcyInjectionExtensions
    {
        public static IServiceCollection AddRateLimitIp(this IServiceCollection services)
        {
            //services.AddRateLimiter(rateCnf =>
            //{
            //    rateCnf.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            //    rateCnf.AddPolicy("IPRateLimit", context =>
            //    {
            //        return RateLimitPartition.GetFixedWindowLimiter(
            //            partitionKey: context.Connection.RemoteIpAddress.ToString(),
            //            factory: partition =>
            //            {
            //                return new FixedWindowRateLimiterOptions
            //                {
            //                    AutoReplenishment = false,
            //                    PermitLimit = 2,
            //                    Window = TimeSpan.FromMinutes(1),
            //                };
            //            });
            //    });
            //});
            return services;
        }
    }
}
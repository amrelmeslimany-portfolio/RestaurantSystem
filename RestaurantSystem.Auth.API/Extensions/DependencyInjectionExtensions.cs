using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RestaurantSystem.Auth.API.Classes;
using RestaurantSystem.Auth.API.Repository;
using RestaurantSystem.Auth.API.Services;

namespace RestaurantSystem.Auth.API.Extensions
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddImportServices(this IServiceCollection services)
        {
            services.AddSingleton<IFileService, FileService>();
            services.AddSingleton<IPasswordService, PasswordService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddTransient<IWrapperRepository, WrapperRepository>();
            return services;
        }

        public static IServiceCollection AddAuthServices(this IServiceCollection services)
        {
            #region Inject Auth

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, conf =>
                {
                    conf.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = KeyStores.JWT_ISSUER,
                        ValidAudience = KeyStores.JWT_AUDIUENCE,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KeyStores.JWT_SECRET_KEY))
                    };

                    conf.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = async context =>
                        {
                            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                            {
                                context.Response.Headers.Append("Token-Expired", "true");
                            }
                            else
                            {
                                context.NoResult();
                                context.Response.StatusCode = 401;
                                context.Response.ContentType = "application/json";
                                var result = JsonSerializer.Serialize(CustomResponse<string>.Fail("Authenticated Faild"));

                                await context.Response.WriteAsync(result);
                            }
                        }
                    };
                });

            services.AddAuthorization();

            services.AddSwaggerGen(options =>
             {
                 options.SwaggerDoc("v1", new OpenApiInfo { Title = "Auth", Version = "v1" });

                 // Add JWT Authentication
                 options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                 {
                     Name = "Authorization",
                     Type = SecuritySchemeType.ApiKey,
                     Scheme = "Bearer",
                     BearerFormat = "JWT",
                     In = ParameterLocation.Header,
                     Description = "Enter your JWT token in this format: Bearer {your token here}"
                 });

                 options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            Array.Empty<string>()
                        }
                    });
             });

            #endregion Inject Auth

            return services;
        }
    }
}
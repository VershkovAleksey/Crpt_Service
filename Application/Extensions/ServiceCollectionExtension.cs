using Abstractions.Infrastructure.Http;
using Abstractions.Services;
using Application.Extensions.Middlewares;
using BL.Infrastructure;
using BL.Infrastructure.Http;
using BL.Services;

namespace Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<ICrptHttpClient, CrptHttpClient>();
        services.AddScoped<INkHttpClient, NkHttpClient>();
        services.AddScoped<WbClient>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMarkingService, MarkingService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<INationalCatalogService, NationalCatalogService>();
        services.AddScoped<IWbService, WbService>();

        services.AddHostedService<WbFbsBackgroundService>();
        return services;
    }
    
    public static IApplicationBuilder UseCurrentUserMiddleware(
        this IApplicationBuilder app)
        => app.UseMiddleware<CurrentUserMiddleware>();
}
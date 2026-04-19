using Microsoft.Extensions.DependencyInjection;
using TICinema.Theater.Application.Services;

namespace TICinema.Theater.Application.DependencyInjection;

public static class ApplicationServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<TheaterApplicationService>();
        return services;
    }
}
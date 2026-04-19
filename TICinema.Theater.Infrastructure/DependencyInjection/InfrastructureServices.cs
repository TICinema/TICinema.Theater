using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Application.Interfaces.Ports;
using TICinema.Theater.Infrastructure.Adapters;
using TICinema.Theater.Infrastructure.Persistence;
using TICinema.Theater.Infrastructure.Repositories;

namespace TICinema.Theater.Infrastructure.DependencyInjection;

public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<TheaterDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        services.AddScoped<ITheaterRepository, TheaterRepository>();
        services.AddScoped<IHallRepository, HallRepository>();
        services.AddScoped<ISeatRepository, SeatRepository>();
        services.AddScoped<IBookingPort, BookingAdapter>();
        return services;
    }
}
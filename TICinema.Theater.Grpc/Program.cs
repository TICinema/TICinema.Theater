using Microsoft.AspNetCore.Server.Kestrel.Core;
using TICinema.Contracts.Protos.Booking;
using TICinema.Theater.Application.DependencyInjection;
using TICinema.Theater.Grpc.Services;
using TICinema.Theater.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5601, o =>
    {
        o.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpcClient<BookingService.BookingServiceClient>(o =>
{
    o.Address = new Uri("http://localhost:5901"); // Порт твоего Booking.Grpc
});

builder.Services.AddGrpc();

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

app.MapGrpcService<TheaterGrpcService>();
app.MapGrpcService<HallGrpcService>();
app.MapGrpcService<SeatGrpcService>();

app.Run();
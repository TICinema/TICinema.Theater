using Grpc.Core;
using TICinema.Contracts.Protos.Theater;
using TICinema.Theater.Application.Services;

namespace TICinema.Theater.Grpc.Services;

public class TheaterGrpcService(TheaterApplicationService theaterService) 
    : TheaterService.TheaterServiceBase
{
    public override async Task<ListTheatersResponse> ListTheaters(ListTheatersRequest request, ServerCallContext context)
    {
        // Просто вызываем наш сервис
        return await theaterService.GetAllAsync();
    }

    public override async Task<GetTheaterResponse> GetTheater(GetTheaterRequest request, ServerCallContext context)
    {
        var response = await theaterService.GetBySlugAsync(request.Slug);

        if (response == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Кинотеатр со слагом {request.Slug} не найден"));
        }

        return response;
    }
    
    public override async Task<CreateTheaterResponse> CreateTheater(CreateTheaterRequest request, ServerCallContext context)
    {
        var result = await theaterService.CreateAsync(request);

        return new CreateTheaterResponse()
        {
            Theater = result
        };
    }
}
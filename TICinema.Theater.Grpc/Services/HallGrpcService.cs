using Grpc.Core;
using TICinema.Contracts.Protos.Hall;
using TICinema.Theater.Application.DTOs;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Application.Mappers;

namespace TICinema.Theater.Grpc.Services;

public class HallGrpcService(IHallRepository hallRepository) : HallService.HallServiceBase
{
    public override async Task<CreateHallResponse> CreateHall(CreateHallRequest request, ServerCallContext context)
    {
        var createHallDto = new CreateHallDataDto(request.Name, Guid.Parse(request.TheaterId));
        var hallEntity = await hallRepository.CreateAsync(createHallDto);

        var createSeatsDto = new CreateSeatsDto
        {
            HallId = hallEntity.Id.ToString(),
            Layout = request.Rows.Select(r => new RowLayoutDto(r.Row, r.Columns, r.Type, r.Price)).ToList()
        };

        await hallRepository.CreateSeats(createSeatsDto);

        return new CreateHallResponse
        {
            Hall = HallMapper.ToProto(hallEntity)
        };
    }

    public override async Task<GetHallResponse> GetHall(GetHallRequest request, ServerCallContext context)
    {
        var hall = await hallRepository.FindById(request.Id);

        if (hall == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Зал не найден"));
        }

        return new GetHallResponse
        {
            Halls = HallMapper.ToProto(hall)
        };
    }

    public override async Task<ListHallsResponse> ListHallsByTheater(ListHallsRequest request, ServerCallContext context)
    {
        var halls = await hallRepository.ListByTheater(request.TheaterId);
        
        var response = new ListHallsResponse();
        response.Hall.AddRange(halls.Select(HallMapper.ToProto));

        return response;
    }
}
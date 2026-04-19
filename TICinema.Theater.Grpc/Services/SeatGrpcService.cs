using Grpc.Core;
using TICinema.Contracts.Protos.Seat;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Application.Interfaces.Ports;
using TICinema.Theater.Application.Mappers;

namespace TICinema.Theater.Grpc.Services;

public class SeatGrpcService(ISeatRepository seatRepository, IBookingPort bookingPort) : SeatService.SeatServiceBase
{
    public override async Task<GetSeatResponse> GetSeat(GetSeatRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out var seatId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid Seat ID"));

        var seat = await seatRepository.GetByIdAsync(seatId);
        
        if (seat == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Seat not found"));

        return new GetSeatResponse { Seat = SeatMapper.ToProto(seat) };
    }

    public override async Task<ListSeatsResponse> ListSeatsByHall(ListSeatsRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.HallId, out var hallId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid Hall ID"));

        // 1. Получаем все места в зале из нашей базы (Theater DB)
        var seats = await seatRepository.GetByHallIdAsync(hallId);

        // 2. Если передан ScreeningId, запрашиваем занятые места у Booking Service
        List<string> reservedSeatIds = [];
        if (!string.IsNullOrEmpty(request.ScreeningId) && Guid.TryParse(request.ScreeningId, out var screeningId))
        {
            // Используем тот самый порт, который мы создали
            reservedSeatIds = await bookingPort.GetReservedSeatsAsync(hallId, screeningId);
        }

        var response = new ListSeatsResponse();
        
        // 3. Маппим места и проставляем статус (как в видео)
        foreach (var seat in seats)
        {
            var seatProto = SeatMapper.ToProto(seat);
            
            // Если ID места есть в списке забронированных — ставим статус "occupied"
            // В противном случае оставляем "available" (или то, что в базе)
            if (reservedSeatIds.Contains(seat.Id.ToString()))
            {
                seatProto.Status = "occupied";
            }
            else 
            {
                seatProto.Status = "available";
            }

            response.Seat.Add(seatProto);
        }

        return response;
    }
}
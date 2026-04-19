using TICinema.Contracts.Protos.Seat;
using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Mappers;

public class SeatMapper
{
    public static Seat ToProto(SeatEntity entity, string status = "available")
    {
        return new Seat
        {
            Id = entity.Id.ToString(),
            Row = entity.Row.ToString(), // Конвертируем int в string
            Number = entity.Number,
            Price = entity.Price,
            Status = status, // По умолчанию ставим "available"
            Type = entity.Type,
            HallId = entity.HallId.ToString()
        };
    }
}
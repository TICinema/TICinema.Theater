using TICinema.Contracts.Protos.Hall;
using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Mappers;

public class HallMapper
{
    public static Hall ToProto(HallEntity entity) => new()
    {
        Id = entity.Id.ToString(),
        Name = entity.Name,
        TheaterId = entity.TheaterId.ToString()
    };
}
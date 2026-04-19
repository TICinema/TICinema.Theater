using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Mappers;

public static class TheaterMapper
{
    public static Contracts.Protos.Theater.Theater ToProto(TheaterEntity entity)
    {
        return new Contracts.Protos.Theater.Theater
        {
            Id = entity.Id.ToString(),
            Name = entity.Name,
            Slug = entity.Slug,
            Address = entity.Address,
            Location = entity.Location
        };
    }
}
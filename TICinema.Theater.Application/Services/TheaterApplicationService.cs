using TICinema.Contracts.Protos.Theater;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Application.Mappers;
using TICinema.Theater.Domain.Entities; // Твой маппер (сейчас создадим)

namespace TICinema.Theater.Application.Services;

public class TheaterApplicationService(ITheaterRepository theaterRepository)
{
    // Аналог метода getAll() из видео
    public async Task<ListTheatersResponse> GetAllAsync()
    {
        var theaters = await theaterRepository.GetAllAsync();

        var response = new ListTheatersResponse();
        // Используем маппер для перегонки Entity -> Proto
        response.Theaters.AddRange(theaters.Select(TheaterMapper.ToProto));

        return response;
    }

    // Аналог метода getOne(slug) из видео
    public async Task<GetTheaterResponse> GetBySlugAsync(string slug)
    {
        var theater = await theaterRepository.GetBySlugAsync(slug);

        if (theater == null)
        {
            return null!;
        }

        return new GetTheaterResponse
        {
            Theater = TheaterMapper.ToProto(theater)
        };
    }
    
    public async Task<Contracts.Protos.Theater.Theater> CreateAsync(CreateTheaterRequest request)
    {
        var theater = new TheaterEntity
        {
            Name = request.Name,
            Slug = request.Slug,
            Address = request.Address,
            Location = request.Location,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await theaterRepository.AddAsync(theater);

        return TheaterMapper.ToProto(result);
    }
}
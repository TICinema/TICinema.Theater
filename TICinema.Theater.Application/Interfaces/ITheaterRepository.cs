using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Interfaces;

public interface ITheaterRepository
{
    Task<IEnumerable<TheaterEntity>> GetAllAsync();
    Task<TheaterEntity?> GetBySlugAsync(string slug);
    Task<TheaterEntity?> GetByIdAsync(Guid id);
    Task<TheaterEntity> AddAsync(TheaterEntity entity);
}
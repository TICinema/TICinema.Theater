using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Interfaces;

public interface ISeatRepository
{
    Task<SeatEntity?> GetByIdAsync(Guid id);
    Task<IEnumerable<SeatEntity>> GetByHallIdAsync(Guid hallId);
}
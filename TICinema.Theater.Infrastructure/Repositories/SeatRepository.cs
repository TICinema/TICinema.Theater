using Microsoft.EntityFrameworkCore;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Domain.Entities;
using TICinema.Theater.Infrastructure.Persistence;

namespace TICinema.Theater.Infrastructure.Repositories;

public class SeatRepository(TheaterDbContext context) : ISeatRepository
{
    public async Task<SeatEntity?> GetByIdAsync(Guid id)
    {
        return await context.Seats.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<SeatEntity>> GetByHallIdAsync(Guid hallId)
    {
        return await context.Seats
            .Where(s => s.HallId == hallId)
            .OrderBy(s => s.Row)
            .ThenBy(s => s.Number)
            .ToListAsync();
    }
}
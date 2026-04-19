using Microsoft.EntityFrameworkCore;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Domain.Entities;
using TICinema.Theater.Infrastructure.Persistence;

namespace TICinema.Theater.Infrastructure.Repositories;

public class TheaterRepository(TheaterDbContext context) : ITheaterRepository
{
    public async Task<IEnumerable<TheaterEntity>> GetAllAsync()
    {
        return await context.Theaters
            .AsNoTracking()
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TheaterEntity?> GetBySlugAsync(string slug)
    {
        if (Guid.TryParse(slug, out var id))
        {
            return await GetByIdAsync(id);
        }

        // 2. Если это обычная строка, ищем по слагу
        return await context.Theaters
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Slug == slug);
    }

    public async Task<TheaterEntity?> GetByIdAsync(Guid id)
    {
        return await context.Theaters
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    
    public async Task<TheaterEntity> AddAsync(TheaterEntity entity)
    {
        context.Theaters.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }
}
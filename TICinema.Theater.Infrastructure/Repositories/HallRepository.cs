using Microsoft.EntityFrameworkCore;
using TICinema.Theater.Application.DTOs;
using TICinema.Theater.Application.Interfaces;
using TICinema.Theater.Domain.Entities;
using TICinema.Theater.Infrastructure.Persistence;

namespace TICinema.Theater.Infrastructure.Repositories;

public class HallRepository(TheaterDbContext context, ITheaterRepository theaterRepository) : IHallRepository
{
    public async Task<HallEntity> CreateAsync(CreateHallDataDto data)
    {
        var hall = new HallEntity
        {
            Id = Guid.NewGuid(),
            Name = data.Name,
            TheaterId = data.TheaterId
        };

        var result = context.Halls.Add(hall).Entity;
        await context.SaveChangesAsync();
        
        return result;
    }

    public async Task<IEnumerable<HallEntity>> FindAll(string? theaterId = null)
    {
        var query = context.Halls
            .Include(h => h.Seats)
            .OrderByDescending(h => h.CreatedAt) 
            .AsNoTracking(); 

        if (!string.IsNullOrEmpty(theaterId))
        {
            if (Guid.TryParse(theaterId, out var guidId))
            {
                query = query.Where(h => h.TheaterId == guidId);
            }
            else 
            {
                return Enumerable.Empty<HallEntity>();
            }
        }
        
        return await query.ToListAsync();
    }

    public async Task<HallEntity?> FindById(string id)
    {
        if (!Guid.TryParse(id, out var guidId)) return null;

        return await context.Halls
            .Include(h => h.Seats) 
            .FirstOrDefaultAsync(h => h.Id == guidId);
    }
    
    public async Task<IEnumerable<HallEntity>> ListByTheater(string theaterId)
    {
        if (!Guid.TryParse(theaterId, out var guidTheaterId)) 
            return Enumerable.Empty<HallEntity>();

        return await context.Halls
            .Where(h => h.TheaterId == guidTheaterId)
            .AsNoTracking()
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();
    }

    public async Task CreateSeats(CreateSeatsDto dto)
    {
        if (!Guid.TryParse(dto.HallId, out var guidHallId))
            throw new ArgumentException("Invalid Hall ID format");

        var seatsToCreate = new List<SeatEntity>();

        foreach (var rowConfig in dto.Layout)
        {
            for (var num = 1; num <= rowConfig.Columns; num++)
            {
                seatsToCreate.Add(new SeatEntity()
                {
                    Row = rowConfig.Row,
                    Number = num,
                    HallId = guidHallId,
                    Type = rowConfig.Type,
                    Price =  rowConfig.Price,
                    X = num,
                    Y = rowConfig.Row
                });
            }
        }

        await context.Seats.AddRangeAsync(seatsToCreate);
        await context.SaveChangesAsync();
    }
}
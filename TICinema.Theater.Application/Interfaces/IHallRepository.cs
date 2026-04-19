using TICinema.Theater.Application.DTOs;
using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Application.Interfaces;

public interface IHallRepository
{
    Task<HallEntity> CreateAsync(CreateHallDataDto data);
    Task<IEnumerable<HallEntity>> FindAll(string? theaterId = null);
    Task<HallEntity?> FindById(string id);
    Task<IEnumerable<HallEntity>> ListByTheater(string theaterId);
    Task CreateSeats(CreateSeatsDto dto);
}
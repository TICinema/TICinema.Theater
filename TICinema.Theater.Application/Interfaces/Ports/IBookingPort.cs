namespace TICinema.Theater.Application.Interfaces.Ports;

public interface IBookingPort
{
    Task<List<string>> GetReservedSeatsAsync(Guid theaterId, Guid screeningId);
}
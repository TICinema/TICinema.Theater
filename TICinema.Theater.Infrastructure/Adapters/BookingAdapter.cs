using TICinema.Contracts.Protos.Booking;
using TICinema.Theater.Application.Interfaces.Ports;

namespace TICinema.Theater.Infrastructure.Adapters;

public class BookingAdapter(BookingService.BookingServiceClient bookingClient) : IBookingPort
{
    public async Task<List<string>> GetReservedSeatsAsync(Guid theaterId, Guid screeningId)
    {
        try
        {
            // Вызываем внешний микросервис бронирования
            var request = new ListReservedSeatsRequest
            {
                // Для театрального сервиса мы можем передать hall_id, если он есть
                ScreeningId = screeningId.ToString()
            };

            var response = await bookingClient.ListReservedSeatsAsync(request);

            return response.ReservedSeatIds.ToList();
        }
        catch (Exception ex)
        {
            // Здесь можно залогировать ошибку связи между сервисами
            Console.WriteLine($"Error calling Booking Service: {ex.Message}");
            return new List<string>();
        }
    }
}
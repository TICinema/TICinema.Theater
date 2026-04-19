namespace TICinema.Theater.Domain.Entities;

public class HallEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid TheaterId { get; set; }
    public List<SeatEntity> Seats { get; set; } = null!;
    public TheaterEntity Theater { get; set; } = null!;
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } =  DateTime.UtcNow;
}
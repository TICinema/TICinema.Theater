namespace TICinema.Theater.Domain.Entities;

public class TheaterEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string? Slug { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Location { get; set; } = string.Empty;

    public List<HallEntity> HallEntities { get; set; } = new();
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<SeatEntity> Seats { get; set; } = new();
}
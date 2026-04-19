namespace TICinema.Theater.Domain.Entities;

public class SeatEntity
{
    public Guid Id { get; set; }

    public int Row { get; set; }
    public int Number { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public string Type { get; set; } = null!;
    public int Price { get; set; }
    
    public Guid HallId { get; set; }
    public HallEntity Hall { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
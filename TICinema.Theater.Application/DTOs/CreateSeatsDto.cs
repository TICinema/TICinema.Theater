namespace TICinema.Theater.Application.DTOs;

public class CreateSeatsDto
{
    public string HallId { get; set; }
    public IEnumerable<RowLayoutDto> Layout { get; set; }
};
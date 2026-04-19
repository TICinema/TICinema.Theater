namespace TICinema.Theater.Application.DTOs;

public record SeatLayoutDto(
    int SeatNumber, 
    int X, 
    int Y, 
    string Type, 
    int Price
);
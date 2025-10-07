namespace ParkingApp.Dto;

public record CreateParkingLotDto(string Name, double Latitude, double Longitude, decimal HourlyRate);
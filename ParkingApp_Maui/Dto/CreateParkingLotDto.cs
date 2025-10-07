namespace ParkingAppMaui.Dto;

public class CreateParkingLotDto
{
    public string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal HourlyRate { get; set; }
}
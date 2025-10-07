namespace ParkingAppMaui.Dto;

public class OccupancyDto
{
    public int Id { get; set; }
    public string CarPlateNumber { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? Cost { get; set; }
    public ParkingSpotDto ParkingSpot { get; set; }
}
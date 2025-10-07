namespace ParkingAppMaui.Dto;

public class HistoryDto
{
    public int Id { get; set; }
    public int ParkingSpotId { get; set; }
    public int ParkingLotId { get; set; }
    public int OldStatus { get; set; }
    public int NewStatus { get; set; }
    public DateTime ChangeDate { get; set; }
    public ParkingSpotDto ParkingSpot { get; set; }
}
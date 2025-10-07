namespace ParkingApp_Web.Dto;

public class ParkingSpotDto
{
    public int Id { get; set; }
    public int ParkingLotId { get; set; }
    public ParkingLotDto ParkingLot { get; set; }
    public string SpotNumber { get; set; }
    public int Status { get; set; } // 0 = Available, 1 = Occupied, 2 = Maintenance
    public ICollection<OccupancyDto> Occupancies { get; set; }
}
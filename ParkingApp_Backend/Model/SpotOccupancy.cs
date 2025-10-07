using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ParkingApp.Model.Enum;

namespace ParkingApp.Model;

public class SpotOccupancy
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ParkingSpotId { get; set; }

    [Required]
    public int ParkingLotId { get; set; }

    [ForeignKey(nameof(ParkingSpotId))]
    public ParkingSpot ParkingSpot { get; set; }

    [Required]
    public OccupancyStatus Status { get; set; }

    public string CarPlateNumber { get; set; }
    
    public string? UserName { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    [Required]
    public decimal Cost { get; set; }
}

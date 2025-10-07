using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ParkingApp.Model.Enum;

namespace ParkingApp.Model;

public class ParkingSpot
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ParkingLotId { get; set; }

    [ForeignKey(nameof(ParkingLotId))]
    public ParkingLot ParkingLot { get; set; }

    [Required]
    public string SpotNumber { get; set; }

    [Required]
    public SpotStatus Status { get; set; }

    public ICollection<SpotStatusHistory> StatusHistories { get; set; }

    public ICollection<SpotOccupancy> Occupancies { get; set; }
}

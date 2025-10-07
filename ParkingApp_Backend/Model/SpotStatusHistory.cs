using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ParkingApp.Model.Enum;

namespace ParkingApp.Model;

public class SpotStatusHistory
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
    public SpotStatus OldStatus { get; set; }

    [Required]
    public SpotStatus NewStatus { get; set; }

    [Required]
    public DateTime ChangeDate { get; set; }
}

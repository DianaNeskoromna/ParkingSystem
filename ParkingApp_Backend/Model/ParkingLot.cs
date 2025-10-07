using System.ComponentModel.DataAnnotations;

namespace ParkingApp.Model;

public class ParkingLot
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    [Required]
    public decimal HourlyRate { get; set; }

    public ICollection<ParkingSpot> Spots { get; set; }
}
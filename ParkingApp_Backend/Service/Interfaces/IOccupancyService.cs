using ParkingApp.Model;

namespace ParkingApp.Service.Interfaces;

public interface IOccupancyService
{
    Task<ParkingSpot?> RandomOccupySpotAsync(int lotId, string carPlate, string username);
    Task<decimal?> CompleteOccupancyAsync(int occupancyId, string username, string role);
    Task<List<SpotOccupancy>> GetOccupanciesBySpotAsync(int spotId);
    Task<List<SpotOccupancy>> GetOccupanciesByLotAsync(int lotId);
    Task<List<SpotOccupancy>> GetAll();
}
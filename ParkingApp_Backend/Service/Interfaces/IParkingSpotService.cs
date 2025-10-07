using ParkingApp.Model;

namespace ParkingApp.Service.Interfaces;

public interface IParkingSpotService
{
    Task<List<ParkingSpot>> GetAllByLotIdAsync(int lotId);
    Task<ParkingSpot> CreateParkingSpotAsync(int lotId);
    Task<bool> MarkSpotMaintenanceAsync(int spotId);
    Task<bool> ReleaseFromMaintenanceAsync(int spotId);
    Task DeleteParkingSpotAsync(int spotId);
}
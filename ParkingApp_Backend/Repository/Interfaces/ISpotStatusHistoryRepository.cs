using ParkingApp.Model;

namespace ParkingApp.Repository.Interfaces;

public interface ISpotStatusHistoryRepository
{
    Task CreateIfChangedAsync(ParkingSpot oldSpot, ParkingSpot updatedSpot);
    Task<List<SpotStatusHistory>> GetAllBySpotIdAsync(int spotId);
    Task<List<SpotStatusHistory>> GetAllByLotIdAsync(int lotId);
    Task<List<SpotStatusHistory>> GetAll();
}
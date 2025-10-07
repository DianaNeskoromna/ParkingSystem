using ParkingApp.Model;

namespace ParkingApp.Repository.Interfaces;

public interface ISpotOccupancyRepository
{
    Task<int> CreateAsync(SpotOccupancy occupancy);
    Task UpdateAsync(SpotOccupancy occupancy);
    Task<List<SpotOccupancy>> GetAllBySpotIdAsync(int spotId);
    Task<List<SpotOccupancy>> GetAllByLotIdAsync(int lotId);
    Task<List<SpotOccupancy>> GetAll();
    Task<SpotOccupancy?> GetByIdAsync(int id);
    Task<List<SpotOccupancy>> GetBySpotIdNotCompletedAsync(int spotId);
}
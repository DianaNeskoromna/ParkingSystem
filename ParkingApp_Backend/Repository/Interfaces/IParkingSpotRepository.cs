using ParkingApp.Model;

namespace ParkingApp.Repository.Interfaces;

public interface IParkingSpotRepository
{
    Task<ParkingSpot> CreateAsync(ParkingSpot spot);
    Task UpdateAsync(ParkingSpot spot);
    Task<List<ParkingSpot>> GetAllByLotIdAsync(int parkingLotId);
    Task<ParkingSpot?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
}
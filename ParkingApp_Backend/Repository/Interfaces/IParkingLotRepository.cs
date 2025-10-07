using ParkingApp.Model;

namespace ParkingApp.Repository.Interfaces;

public interface IParkingLotRepository
{
    Task<ParkingLot> CreateAsync(ParkingLot lot);
    Task<ParkingLot> UpdateAsync(ParkingLot lot);
    Task<List<ParkingLot>> GetAllAsync();
    Task<ParkingLot?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
}

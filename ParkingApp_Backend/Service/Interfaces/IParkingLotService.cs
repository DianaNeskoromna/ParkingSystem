using ParkingApp.Model;

namespace ParkingApp.Service.Interfaces;

public interface IParkingLotService
{
    Task<List<ParkingLot>> GetAllAsync();
    Task<ParkingLot?> GetByIdAsync(int id);
    Task<ParkingLot> CreateParkingLotAsync(string name, double lat, double lon, decimal hourlyRate);
    Task<ParkingLot?> UpdateParkingLotAsync(int id, string name, double lat, double lon, decimal hourlyRate);
    Task DeleteParkingLotAsync(int id);
}
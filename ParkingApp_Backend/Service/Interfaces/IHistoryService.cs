using ParkingApp.Model;

namespace ParkingApp.Service.Interfaces;

public interface IHistoryService
{
    Task<List<SpotStatusHistory>> GetHistoryBySpotAsync(int spotId);
    Task<List<SpotStatusHistory>> GetHistoryByLotAsync(int lotId);
    Task<List<SpotStatusHistory>> GetAll();
}
using ParkingApp.Model;
using ParkingApp.Repository.Interfaces;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Service.Implementations;

public class HistoryService : IHistoryService
{
    private readonly ISpotStatusHistoryRepository _historyRepo;

    public HistoryService(ISpotStatusHistoryRepository historyRepo)
    {
        _historyRepo = historyRepo;
    }

    public async Task<List<SpotStatusHistory>> GetHistoryBySpotAsync(int spotId)
        => (await _historyRepo.GetAllBySpotIdAsync(spotId))
            .OrderByDescending(h => h.ChangeDate).ToList();

    public async Task<List<SpotStatusHistory>> GetHistoryByLotAsync(int lotId)
        => (await _historyRepo.GetAllByLotIdAsync(lotId))
            .OrderByDescending(h => h.ChangeDate).ToList();    
    
    public async Task<List<SpotStatusHistory>> GetAll()
        => (await _historyRepo.GetAll())
            .OrderByDescending(h => h.ChangeDate).ToList();
}

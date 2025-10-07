using ParkingApp.Model;
using ParkingApp.Model.Enum;
using ParkingApp.Repository.Interfaces;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Service.Implementations;

public class ParkingSpotService : IParkingSpotService
{
    private readonly IParkingSpotRepository _spotRepo;

    public ParkingSpotService(IParkingSpotRepository spotRepo)
    {
        _spotRepo = spotRepo;
    }

    public async Task<List<ParkingSpot>> GetAllByLotIdAsync(int lotId)
        => await _spotRepo.GetAllByLotIdAsync(lotId);
    
    public async Task<ParkingSpot> CreateParkingSpotAsync(int lotId)
    {
        var spots = await _spotRepo.GetAllByLotIdAsync(lotId);
        var number = $"{lotId}_{spots.Count + 1}";

        var newSpot = new ParkingSpot
        {
            ParkingLotId = lotId,
            SpotNumber = number,
            Status = SpotStatus.Available
        };

        return await _spotRepo.CreateAsync(newSpot);
    }

    public async Task<bool> MarkSpotMaintenanceAsync(int spotId)
    {
        var spot = await _spotRepo.GetByIdAsync(spotId);
        if (spot == null || spot.Status != SpotStatus.Available)
            return false;

        spot.Status = SpotStatus.Maintenance;
        await _spotRepo.UpdateAsync(spot);
        return true;
    }

    public async Task<bool> ReleaseFromMaintenanceAsync(int spotId)
    {
        var spot = await _spotRepo.GetByIdAsync(spotId);
        if (spot == null || spot.Status != SpotStatus.Maintenance)
            return false;

        spot.Status = SpotStatus.Available;
        await _spotRepo.UpdateAsync(spot);
        return true;
    }

    public async Task DeleteParkingSpotAsync(int spotId)
    {
        var spot = await _spotRepo.GetByIdAsync(spotId);
        if (spot == null)
            throw new InvalidOperationException("Parking spot not found.");

        if (spot.Status == SpotStatus.Occupied)
            throw new InvalidOperationException("Parking spot is occupied. Please release it first.");

        await _spotRepo.DeleteAsync(spotId);
    }
}

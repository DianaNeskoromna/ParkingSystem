using ParkingApp.Model;
using ParkingApp.Model.Enum;
using ParkingApp.Repository.Interfaces;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Service.Implementations;

public class OccupancyService : IOccupancyService
{
    private readonly IParkingSpotRepository _spotRepo;
    private readonly IParkingLotRepository _lotRepo;
    private readonly ISpotOccupancyRepository _occupancyRepo;

    public OccupancyService(IParkingSpotRepository spotRepo, IParkingLotRepository lotRepo, ISpotOccupancyRepository occupancyRepo)
    {
        _spotRepo = spotRepo;
        _lotRepo = lotRepo;
        _occupancyRepo = occupancyRepo;
    }

    public async Task<ParkingSpot?> RandomOccupySpotAsync(int lotId, string carPlate, string username)
    {
        var occupanciesByLotAndPlate = (await _occupancyRepo.GetAllByLotIdAsync(lotId))
            .Where(o => o.CarPlateNumber == carPlate)
            .ToList();

        if (occupanciesByLotAndPlate.Count > 0)
        {
            throw new InvalidOperationException("Occupancy for this plate and lot already exists.");
        }
        
        var freeSpot = (await _spotRepo.GetAllByLotIdAsync(lotId))
            .Where(s => s.Status == SpotStatus.Available)
            .OrderBy(_ => Guid.NewGuid())
            .FirstOrDefault();

        if (freeSpot == null) return null;

        freeSpot.Status = SpotStatus.Occupied;
        await _spotRepo.UpdateAsync(freeSpot);

        var occupancy = new SpotOccupancy
        {
            ParkingLotId = lotId,
            ParkingSpotId = freeSpot.Id,
            CarPlateNumber = carPlate,
            StartTime = DateTime.UtcNow,
            Status = OccupancyStatus.Active,
            UserName = username,
            Cost = 0
        };

        await _occupancyRepo.CreateAsync(occupancy);
        return await _spotRepo.GetByIdAsync(freeSpot.Id);
    }

    public async Task<decimal?> CompleteOccupancyAsync(int spotId, string username, string role)
    {
        var activeOccupancies = await _occupancyRepo.GetBySpotIdNotCompletedAsync(spotId);
        if (activeOccupancies.Count == 0)
            throw new InvalidOperationException("Occupancy not found or not active.");
        
        if (activeOccupancies.Count > 1)
            throw new InvalidOperationException("More than one active occupancy found.");
        
        var occ = activeOccupancies[0];

        if (occ.UserName != username && !(role == "admin" || role == "desktop"))
        {
            throw new InvalidOperationException("Occupancy can be completed only by owner or admin.");
        }

        occ.EndTime = DateTime.UtcNow;
        occ.Status = OccupancyStatus.Completed;

        var lot = await _lotRepo.GetByIdAsync(occ.ParkingLotId);
        var duration = occ.EndTime.Value - occ.StartTime;
        occ.Cost = (decimal)Math.Ceiling(duration.TotalHours) * lot!.HourlyRate;

        var spot = await _spotRepo.GetByIdAsync(occ.ParkingSpotId);
        if (spot != null)
        {
            spot.Status = SpotStatus.Available;
            await _spotRepo.UpdateAsync(spot);
        }

        await _occupancyRepo.UpdateAsync(occ);
        return occ.Cost;
    }

    public async Task<List<SpotOccupancy>> GetOccupanciesBySpotAsync(int spotId)
        => (await _occupancyRepo.GetAllBySpotIdAsync(spotId))
            .OrderByDescending(o => o.StartTime).ToList();

    public async Task<List<SpotOccupancy>> GetOccupanciesByLotAsync(int lotId)
        => (await _occupancyRepo.GetAllByLotIdAsync(lotId))
            .OrderByDescending(o => o.StartTime).ToList();
    
    public async Task<List<SpotOccupancy>> GetAll()
        => (await _occupancyRepo.GetAll())
            .OrderByDescending(o => o.StartTime).ToList();
}
using Microsoft.EntityFrameworkCore;
using ParkingApp.Model;
using ParkingApp.Model.Enum;
using ParkingApp.Repository.Interfaces;

namespace ParkingApp.Repository.Implementations;

public class SpotOccupancyRepository : ISpotOccupancyRepository
{
    private readonly ParkingDbContext _context;
    public SpotOccupancyRepository(ParkingDbContext context) => _context = context;

    public async Task<int> CreateAsync(SpotOccupancy occupancy)
    {
        _context.SpotOccupancies.Add(occupancy);
        await _context.SaveChangesAsync();
        return occupancy.Id;
    }

    public async Task UpdateAsync(SpotOccupancy occupancy)
    {
        _context.SpotOccupancies.Update(occupancy);
        await _context.SaveChangesAsync();
    }
    
    public async Task<SpotOccupancy?> GetByIdAsync(int id) => 
        await _context.SpotOccupancies
            .Include(o => o.ParkingSpot)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<SpotOccupancy>> GetAllBySpotIdAsync(int spotId) =>
        await _context.SpotOccupancies
            .Include(o => o.ParkingSpot)   
            .Where(o => o.ParkingSpotId == spotId).ToListAsync();
    
    public async Task<List<SpotOccupancy>> GetAll() =>
        await _context.SpotOccupancies
            .Include(o => o.ParkingSpot).ToListAsync();


    public async Task<List<SpotOccupancy>> GetAllByLotIdAsync(int lotId) =>
        await _context.SpotOccupancies
            .Include(o => o.ParkingSpot)
            .Where(o => o.ParkingLotId == lotId).ToListAsync();
    
    public async Task<List<SpotOccupancy>> GetBySpotIdNotCompletedAsync(int spotId) =>
        await _context.SpotOccupancies
            .Include(o => o.ParkingSpot)
            .Where(o => o.ParkingSpotId == spotId && o.Status == OccupancyStatus.Active)
            .ToListAsync();
}
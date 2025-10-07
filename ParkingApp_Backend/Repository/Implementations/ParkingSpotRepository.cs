using Microsoft.EntityFrameworkCore;
using ParkingApp.Model;
using ParkingApp.Repository.Interfaces;

namespace ParkingApp.Repository.Implementations;

public class ParkingSpotRepository : IParkingSpotRepository
{
    private readonly ParkingDbContext _context;
    private readonly ISpotStatusHistoryRepository _historyRepo;
    
    public ParkingSpotRepository(ParkingDbContext context, ISpotStatusHistoryRepository historyRepo)
    {
        _context = context;
        _historyRepo = historyRepo;
    }
    
    public async Task<ParkingSpot> CreateAsync(ParkingSpot spot)
    {
        _context.ParkingSpots.Add(spot);
        await _context.SaveChangesAsync();
        return spot;
    }

    public async Task UpdateAsync(ParkingSpot spot)
    {
        var existing = await _context.ParkingSpots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == spot.Id);
        if (existing != null)
        {
            await _historyRepo.CreateIfChangedAsync(existing, spot);
        }
        _context.ParkingSpots.Update(spot);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ParkingSpot>> GetAllByLotIdAsync(int lotId) =>
        await _context.ParkingSpots
            .Include(s => s.StatusHistories)
            .Include(s => s.Occupancies)
            .Include(s => s.ParkingLot)
            .Where(s => s.ParkingLotId == lotId).ToListAsync();

    public async Task<ParkingSpot?> GetByIdAsync(int id) => 
        await _context.ParkingSpots
            .Include(s => s.StatusHistories)
            .Include(s => s.Occupancies)
            .Include(s => s.ParkingLot)
            .FirstOrDefaultAsync(spot => spot.Id == id);

    public async Task DeleteAsync(int id)
    {
        var spot = await _context.ParkingSpots.FindAsync(id);
        if (spot != null)
        {
            var histories = _context.SpotStatusHistories.Where(h => h.ParkingSpotId == id);
            var occupancies = _context.SpotOccupancies.Where(o => o.ParkingSpotId == id);

            _context.SpotStatusHistories.RemoveRange(histories);
            _context.SpotOccupancies.RemoveRange(occupancies);
            _context.ParkingSpots.Remove(spot);

            await _context.SaveChangesAsync();
        }
    }
}
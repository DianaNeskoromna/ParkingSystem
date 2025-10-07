using Microsoft.EntityFrameworkCore;
using ParkingApp.Model;
using ParkingApp.Repository.Interfaces;

namespace ParkingApp.Repository.Implementations;

public class SpotStatusHistoryRepository : ISpotStatusHistoryRepository
{
    private readonly ParkingDbContext _context;
    public SpotStatusHistoryRepository(ParkingDbContext context) => _context = context;

    public async Task CreateIfChangedAsync(ParkingSpot oldSpot, ParkingSpot updatedSpot)
    {
        if (oldSpot.Status != updatedSpot.Status)
        {
            var history = new SpotStatusHistory
            {
                ParkingSpotId = oldSpot.Id,
                ParkingLotId = oldSpot.ParkingLotId,
                OldStatus = oldSpot.Status,
                NewStatus = updatedSpot.Status,
                ChangeDate = DateTime.UtcNow
            };
            _context.SpotStatusHistories.Add(history);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<SpotStatusHistory>> GetAllBySpotIdAsync(int spotId) =>
        await _context.SpotStatusHistories
            .Include(o => o.ParkingSpot)
            .Where(h => h.ParkingSpotId == spotId).ToListAsync();

    public async Task<List<SpotStatusHistory>> GetAllByLotIdAsync(int lotId) =>
        await _context.SpotStatusHistories
            .Include(o => o.ParkingSpot)
            .Where(h => h.ParkingLotId == lotId).ToListAsync();
    
    public async Task<List<SpotStatusHistory>> GetAll() =>
        await _context.SpotStatusHistories
            .Include(o => o.ParkingSpot).ToListAsync();
}
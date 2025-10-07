using Microsoft.EntityFrameworkCore;
using ParkingApp.Model;
using ParkingApp.Repository.Interfaces;

namespace ParkingApp.Repository.Implementations;

public class ParkingLotRepository : IParkingLotRepository
{
    private readonly ParkingDbContext _context;
    public ParkingLotRepository(ParkingDbContext context) => _context = context;

    public async Task<ParkingLot> CreateAsync(ParkingLot lot)
    {
        _context.ParkingLots.Add(lot);
        await _context.SaveChangesAsync();
        return lot;
    }

    public async Task<ParkingLot> UpdateAsync(ParkingLot lot)
    {
        _context.ParkingLots.Update(lot);
        await _context.SaveChangesAsync();
        return lot;
    }

    public async Task<List<ParkingLot>> GetAllAsync() => 
        await _context.ParkingLots.Include(l => l.Spots).ToListAsync();

    public async Task<ParkingLot?> GetByIdAsync(int id) => 
        await _context.ParkingLots.Include(l => l.Spots).FirstOrDefaultAsync(lot => lot.Id == id);

    public async Task DeleteAsync(int id)
    {
        var lot = await _context.ParkingLots.FindAsync(id);
        if (lot != null)
        {
            var spots = await _context.ParkingSpots.Where(s => s.ParkingLotId == id).ToListAsync();
            var spotIds = spots.Select(s => s.Id).ToList();

            var histories = _context.SpotStatusHistories.Where(h => h.ParkingLotId == id);
            var occupancies = _context.SpotOccupancies.Where(o => o.ParkingLotId == id);

            _context.SpotStatusHistories.RemoveRange(histories);
            _context.SpotOccupancies.RemoveRange(occupancies);
            _context.ParkingSpots.RemoveRange(spots);
            _context.ParkingLots.Remove(lot);

            await _context.SaveChangesAsync();
        }
    }
}
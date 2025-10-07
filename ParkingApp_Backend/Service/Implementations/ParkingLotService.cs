using ParkingApp.Model;
using ParkingApp.Repository.Interfaces;
using ParkingApp.Service.Interfaces;

namespace ParkingApp.Service.Implementations;

public class ParkingLotService : IParkingLotService
{
    private readonly IParkingLotRepository _lotRepo;

    public ParkingLotService(IParkingLotRepository lotRepo)
    {
        _lotRepo = lotRepo;
    }
    
    public async Task<List<ParkingLot>> GetAllAsync() => await _lotRepo.GetAllAsync();
    
    public async Task<ParkingLot?> GetByIdAsync(int id) => await _lotRepo.GetByIdAsync(id);

    public async Task<ParkingLot> CreateParkingLotAsync(string name, double lat, double lon, decimal hourlyRate)
    {
        return await _lotRepo.CreateAsync(new ParkingLot
        {
            Name = name,
            Latitude = lat,
            Longitude = lon,
            HourlyRate = hourlyRate
        });
    }

    public async Task<ParkingLot?> UpdateParkingLotAsync(int id, string name, double lat, double lon, decimal hourlyRate)
    {
        var lot = await _lotRepo.GetByIdAsync(id);
        if (lot != null)
        {
            lot.Name = name;
            lot.Latitude = lat;
            lot.Longitude = lon;
            lot.HourlyRate = hourlyRate;
            return await _lotRepo.UpdateAsync(lot);
        }

        return null;
    }

    public async Task DeleteParkingLotAsync(int id) => await _lotRepo.DeleteAsync(id);
}
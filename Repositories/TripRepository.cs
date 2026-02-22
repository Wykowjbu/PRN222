using Microsoft.EntityFrameworkCore;
using TravelManagementApp.Data;
using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly TravelCenterDbContext _context;

        public TripRepository(TravelCenterDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trip>> GetAllTripsAsync()
        {
            return await _context.Trips.ToListAsync();
        }

        public async Task<Trip?> GetTripByIdAsync(int id)
        {
            return await _context.Trips
                .FirstOrDefaultAsync(m => m.Tripid == id);
        }

        public async Task<Trip> CreateTripAsync(Trip trip)
        {
            _context.Add(trip);
            await _context.SaveChangesAsync();
            return trip;
        }

        public async Task<Trip> UpdateTripAsync(Trip trip)
        {
            _context.Update(trip);
            await _context.SaveChangesAsync();
            return trip;
        }

        public async Task<bool> DeleteTripAsync(int id)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip == null)
            {
                return false;
            }

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TripExistsAsync(int id)
        {
            return await _context.Trips.AnyAsync(e => e.Tripid == id);
        }
    }
}

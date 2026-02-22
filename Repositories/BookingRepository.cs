using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TravelManagementApp.Data;
using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public class BookingRepository : Controller, IBookingRepository
    {
        private readonly TravelCenterDbContext _context;

        public BookingRepository(TravelCenterDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Trip)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Trip)
                .FirstOrDefaultAsync(m => m.Bookingid == id);
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            _context.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking> UpdateBookingAsync(Booking booking)
        {
            _context.Update(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return false;
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> BookingExistsAsync(int id)
        {
            return await _context.Bookings.AnyAsync(e => e.Bookingid == id);
        }
    }
}

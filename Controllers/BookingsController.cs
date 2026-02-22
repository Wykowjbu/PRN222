using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TravelManagementApp.Constants;
using TravelManagementApp.Data;
using TravelManagementApp.Models;
using TravelManagementApp.Services;

namespace TravelManagementApp.Controllers
{
    [Authorize(Policy = Policies.CustomerOrAdmin)]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly TravelCenterDbContext _context;

        public BookingsController(IBookingService bookingService, TravelCenterDbContext context)
        {
            _bookingService = bookingService;
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            
            // Nếu là Customer, chỉ hiển thị booking của họ
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    bookings = bookings.Where(b => b.Customerid == customerId);
                }
            }
            
            return View(bookings);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null)
            {
                return NotFound();
            }

            // Customer chỉ xem được booking của mình
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    if (booking.Customerid != customerId)
                    {
                        return Forbid();
                    }
                }
            }

            return View(booking);
        }

        // GET: Bookings/Create - Customer có thể tạo booking
        public IActionResult Create()
        {
            // Nếu là Customer, tự động set Customerid
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    ViewData["Customerid"] = customerId;
                    ViewData["IsCustomer"] = true;
                }
            }
            else
            {
                ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname");
                ViewData["IsCustomer"] = false;
            }
            
            ViewData["Tripid"] = new SelectList(_context.Trips, "Tripid", "Destination");
            return View();
        }

        // POST: Bookings/Create - Customer có thể tạo booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Bookingid,Tripid,Customerid,Bookingdate,Status")] Booking booking)
        {
            // Nếu là Customer, force set Customerid để tránh manipulate
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    booking.Customerid = customerId;
                }
            }

            if (ModelState.IsValid)
            {
                await _bookingService.CreateBookingAsync(booking);
                return RedirectToAction(nameof(Index));
            }
            
            if (User.IsInRole(Roles.Customer))
            {
                ViewData["Customerid"] = booking.Customerid;
                ViewData["IsCustomer"] = true;
            }
            else
            {
                ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
                ViewData["IsCustomer"] = false;
            }
            ViewData["Tripid"] = new SelectList(_context.Trips, "Tripid", "Destination", booking.Tripid);
            return View(booking);
        }

        // GET: Bookings/Edit/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
            ViewData["Tripid"] = new SelectList(_context.Trips, "Tripid", "Destination", booking.Tripid);
            return View(booking);
        }

        // POST: Bookings/Edit/5 - Chỉ Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int id, [Bind("Bookingid,Tripid,Customerid,Bookingdate,Status")] Booking booking)
        {
            if (id != booking.Bookingid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _bookingService.UpdateBookingAsync(booking);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _bookingService.BookingExistsAsync(booking.Bookingid))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
            ViewData["Tripid"] = new SelectList(_context.Trips, "Tripid", "Destination", booking.Tripid);
            return View(booking);
        }

        // GET: Bookings/Delete/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5 - Chỉ Admin
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookingService.DeleteBookingAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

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
        public async Task<IActionResult> Index(string? status = null, int? customerId = null,
            DateOnly? dateFrom = null, DateOnly? dateTo = null, int? tripId = null)
        {
            var bookings = await _bookingService.GetAllBookingsAsync();

            // Customer chỉ thấy booking của mình
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int custId))
                    bookings = bookings.Where(b => b.Customerid == custId);
            }

            // Filter by customer (Admin only)
            if (customerId.HasValue)
                bookings = bookings.Where(b => b.Customerid == customerId.Value);

            // Filter by date range
            if (dateFrom.HasValue)
                bookings = bookings.Where(b => b.Bookingdate >= dateFrom.Value);
            if (dateTo.HasValue)
                bookings = bookings.Where(b => b.Bookingdate <= dateTo.Value);

            // Filter by trip
            if (tripId.HasValue)
                bookings = bookings.Where(b => b.Tripid == tripId.Value);

            // Filter by status
            if (!string.IsNullOrEmpty(status))
                bookings = bookings.Where(b => b.Status == status);

            // Pass filter data to view
            ViewBag.Customers = _context.Customers.OrderBy(c => c.Fullname).ToList();
            ViewBag.Trips = _context.Trips.OrderBy(t => t.Destination).ToList();
            ViewBag.CustomerFilter = customerId;
            ViewBag.DateFrom = dateFrom;
            ViewBag.DateTo = dateTo;
            ViewBag.TripFilter = tripId;
            ViewBag.StatusFilter = status;
            return View(bookings);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null) return NotFound();

            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId) && booking.Customerid != customerId)
                    return Forbid();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create(int? tripId = null)
        {
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    var customer = _context.Customers.Find(customerId);
                    ViewData["CustomerName"] = customer?.Fullname ?? User.FindFirst(ClaimTypes.GivenName)?.Value;
                    ViewData["Customerid"]   = customerId;
                    ViewData["IsCustomer"]   = true;
                }
            }
            else
            {
                ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname");
                ViewData["IsCustomer"] = false;
            }

            // Pass active trips only for dropdown
            var trips = _context.Trips.OrderBy(t => t.Destination).ToList();
            ViewData["Tripid"] = new SelectList(trips, "Tripid", "Destination", tripId);
            ViewData["StatusOptions"] = new SelectList(new[] { "Pending", "Confirmed", "Cancelled" });
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Bookingid,Tripid,Customerid,Bookingdate,Status")] Booking booking)
        {
            // Force set customer for Customer role
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                    booking.Customerid = customerId;
            }

            // Auto-set booking date to today
            booking.Bookingdate = DateOnly.FromDateTime(DateTime.Today);

            ModelState.Remove("Customer");
            ModelState.Remove("Trip");

            if (ModelState.IsValid)
            {
                await _bookingService.CreateBookingAsync(booking);
                TempData["Toast"] = "Đặt chỗ thành công!";
                return RedirectToAction(nameof(Index));
            }

            // Re-populate ViewData on error
            if (User.IsInRole(Roles.Customer))
            {
                var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(customerIdClaim, out int customerId))
                {
                    var customer = _context.Customers.Find(customerId);
                    ViewData["CustomerName"] = customer?.Fullname;
                    ViewData["Customerid"]   = customerId;
                    ViewData["IsCustomer"]   = true;
                }
            }
            else
            {
                ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
                ViewData["IsCustomer"] = false;
            }

            ViewData["Tripid"] = new SelectList(_context.Trips.OrderBy(t => t.Destination), "Tripid", "Destination", booking.Tripid);
            ViewData["StatusOptions"] = new SelectList(new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
            return View(booking);
        }

        // GET: Bookings/Edit/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null) return NotFound();

            ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
            ViewData["Tripid"]     = new SelectList(_context.Trips.OrderBy(t => t.Destination), "Tripid", "Destination", booking.Tripid);
            ViewData["StatusOptions"] = new SelectList(new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
            return View(booking);
        }

        // POST: Bookings/Edit/5 - Chỉ Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int id, [Bind("Bookingid,Tripid,Customerid,Bookingdate,Status")] Booking booking)
        {
            if (id != booking.Bookingid) return NotFound();

            ModelState.Remove("Customer");
            ModelState.Remove("Trip");

            if (ModelState.IsValid)
            {
                if (booking.Status.Equals("Confirmed"))
                {
                    booking.Bookingdate=DateOnly.FromDateTime(DateTime.Now);
                }
                try { await _bookingService.UpdateBookingAsync(booking); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _bookingService.BookingExistsAsync(booking.Bookingid)) return NotFound();
                    else throw;
                }
                TempData["Toast"] = "Cập nhật đặt chỗ thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Customerid"] = new SelectList(_context.Customers, "Customerid", "Fullname", booking.Customerid);
            ViewData["Tripid"]     = new SelectList(_context.Trips.OrderBy(t => t.Destination), "Tripid", "Destination", booking.Tripid);
            ViewData["StatusOptions"] = new SelectList(new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
     
            return View(booking);
        }

        // GET: Bookings/Delete/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _bookingService.GetBookingByIdAsync(id.Value);
            if (booking == null) return NotFound();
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

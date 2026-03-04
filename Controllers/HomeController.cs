using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelManagementApp.Data;
using TravelManagementApp.Models;

namespace TravelManagementApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TravelCenterDbContext _context;

        public HomeController(ILogger<HomeController> logger, TravelCenterDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return RedirectToAction("Login", "Login");

            if (User.IsInRole("Admin"))
            {
                ViewBag.TotalTrips     = _context.Trips.Count();
                ViewBag.TotalCustomers = _context.Customers.Count();
                ViewBag.TotalBookings  = _context.Bookings.Count();
                ViewBag.PendingBookings = _context.Bookings.Count(b => b.Status == "Pending");
                ViewBag.ActiveTrips    = _context.Trips.Count(t => t.Status == "Active");
                ViewBag.RecentBookings = _context.Bookings
                    .OrderByDescending(b => b.Bookingdate)
                    .Take(10)
                    .ToList();
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Trips");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

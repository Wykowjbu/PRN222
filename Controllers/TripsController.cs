using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelManagementApp.Constants;
using TravelManagementApp.Models;
using TravelManagementApp.Services;

namespace TravelManagementApp.Controllers
{
    [Authorize(Policy = Policies.CustomerOrAdmin)]
    public class TripsController : Controller
    {
        private readonly ITripService _tripService;

        public TripsController(ITripService tripService)
        {
            _tripService = tripService;
        }

        // GET: Trips
        public async Task<IActionResult> Index(string? status = null)
        {
            var trips = await _tripService.GetAllTripsAsync();

            if (!string.IsNullOrEmpty(status))
                trips = trips.Where(t => t.Status == status);

            ViewBag.StatusFilter = status;
            return View(trips);
        }

        // GET: Trips/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _tripService.GetTripByIdAsync(id.Value);
            if (trip == null) return NotFound();

            return View(trip);
        }

        // GET: Trips/Create - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Trips/Create - Chỉ Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Create([Bind("Tripid,Code,Destination,Price,Status")] Trip trip)
        {
            if (ModelState.IsValid)
            {
                await _tripService.CreateTripAsync(trip);
                return RedirectToAction(nameof(Index));
            }
            return View(trip);
        }

        // GET: Trips/Edit/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var trip = await _tripService.GetTripByIdAsync(id.Value);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // POST: Trips/Edit/5 - Chỉ Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Edit(int id, [Bind("Tripid,Code,Destination,Price,Status")] Trip trip)
        {
            if (id != trip.Tripid) return NotFound();

            if (ModelState.IsValid)
            {
                try { await _tripService.UpdateTripAsync(trip); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _tripService.TripExistsAsync(trip.Tripid)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(trip);
        }

        // GET: Trips/Delete/5 - Chỉ Admin
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var trip = await _tripService.GetTripByIdAsync(id.Value);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // POST: Trips/Delete/5 - Chỉ Admin
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _tripService.DeleteTripAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

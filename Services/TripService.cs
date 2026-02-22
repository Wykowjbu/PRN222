using Microsoft.AspNetCore.Mvc;
using TravelManagementApp.Models;
using TravelManagementApp.Repositories;

namespace TravelManagementApp.Services
{
    public class TripService : ITripService
    {
        private readonly ITripRepository _tripRepository;

        public TripService(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
        }

        public async Task<IEnumerable<Trip>> GetAllTripsAsync()
        {
            return await _tripRepository.GetAllTripsAsync();
        }

        public async Task<Trip?> GetTripByIdAsync(int id)
        {
            return await _tripRepository.GetTripByIdAsync(id);
        }

        public async Task<Trip> CreateTripAsync(Trip trip)
        {
            return await _tripRepository.CreateTripAsync(trip);
        }

        public async Task<Trip> UpdateTripAsync(Trip trip)
        {
            return await _tripRepository.UpdateTripAsync(trip);
        }

        public async Task<bool> DeleteTripAsync(int id)
        {
            return await _tripRepository.DeleteTripAsync(id);
        }

        public async Task<bool> TripExistsAsync(int id)
        {
            return await _tripRepository.TripExistsAsync(id);
        }
    }
}

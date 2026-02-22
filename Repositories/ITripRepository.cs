using Microsoft.AspNetCore.Mvc;
using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public interface ITripRepository
    {
        Task<IEnumerable<Trip>> GetAllTripsAsync();
        Task<Trip?> GetTripByIdAsync(int id);
        Task<Trip> CreateTripAsync(Trip trip);
        Task<Trip> UpdateTripAsync(Trip trip);
        Task<bool> DeleteTripAsync(int id);
        Task<bool> TripExistsAsync(int id);
    }
}

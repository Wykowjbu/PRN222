using TravelManagementApp.Models;

namespace TravelManagementApp.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task<Customer?> GetByCodeAsync(string code);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer> UpdateCustomerAsync(Customer customer);
        Task<bool> DeleteCustomerAsync(int id);
        Task<bool> CustomerExistsAsync(int id);
        Task<bool> CodeExistsAsync(string code);
        Task<(bool Success, string? Error)> ChangePasswordAsync(int customerId, string oldPassword, string newPassword);
        Task<Customer> UpdateProfileAsync(int customerId, string fullname, string? email, int? age);
    }
}


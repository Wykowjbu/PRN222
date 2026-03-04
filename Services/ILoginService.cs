using TravelManagementApp.Models;

namespace TravelManagementApp.Services
{
    public interface ILoginService
    {
        bool ValidateUser(string code, string password);
        Customer? AuthenticateUser(string code, string password);
        Task<Customer> RegisterAsync(Customer customer);
    }
}

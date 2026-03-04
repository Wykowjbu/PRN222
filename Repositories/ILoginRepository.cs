using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public interface ILoginRepository 
    {
        Customer? GetCustomer(string code);
    }
}

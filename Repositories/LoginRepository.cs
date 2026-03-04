using TravelManagementApp.Data;
using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly TravelCenterDbContext _context;

        public LoginRepository(TravelCenterDbContext context)
        {
            _context = context;
        }

        public Customer? GetCustomer(string code)
        {
            var resutl= _context.Customers.FirstOrDefault(c => c.Code == code);
            return resutl;
        }
    }
}

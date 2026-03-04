using Microsoft.EntityFrameworkCore;
using TravelManagementApp.Data;
using TravelManagementApp.Models;

namespace TravelManagementApp.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly TravelCenterDbContext _context;

        public CustomerRepository(TravelCenterDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(m => m.Customerid == id);
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            _context.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            _context.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return false;
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CustomerExistsAsync(int id)
        {
            return await _context.Customers.AnyAsync(e => e.Customerid == id);
        }

        public async Task<Customer?> GetByCodeAsync(string code)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Code == code);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _context.Customers.AnyAsync(c => c.Code == code);
        }
    }
}

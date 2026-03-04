using TravelManagementApp.Models;
using TravelManagementApp.Repositories;

namespace TravelManagementApp.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllCustomersAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _customerRepository.GetCustomerByIdAsync(id);
        }

        public async Task<Customer?> GetByCodeAsync(string code)
        {
            return await _customerRepository.GetByCodeAsync(code);
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            return await _customerRepository.CreateCustomerAsync(customer);
        }

        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            return await _customerRepository.UpdateCustomerAsync(customer);
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            return await _customerRepository.DeleteCustomerAsync(id);
        }

        public async Task<bool> CustomerExistsAsync(int id)
        {
            return await _customerRepository.CustomerExistsAsync(id);
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _customerRepository.CodeExistsAsync(code);
        }

        public async Task<(bool Success, string? Error)> ChangePasswordAsync(int customerId, string oldPassword, string newPassword)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return (false, "Không tìm thấy tài khoản");

            if (customer.Password != oldPassword)
                return (false, "Mật khẩu hiện tại không đúng");

            customer.Password = newPassword;
            await _customerRepository.UpdateCustomerAsync(customer);
            return (true, null);
        }

        public async Task<Customer> UpdateProfileAsync(int customerId, string fullname, string? email, int? age)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId);
            if (customer == null) throw new Exception("Không tìm thấy tài khoản");

            customer.Fullname = fullname;
            customer.Email = email;
            customer.Age = age;
            return await _customerRepository.UpdateCustomerAsync(customer);
        }
    }
}


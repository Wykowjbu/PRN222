using TravelManagementApp.Models;
using TravelManagementApp.Repositories;

namespace TravelManagementApp.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly ICustomerRepository _customerRepository;

        public LoginService(ILoginRepository loginRepository, ICustomerRepository customerRepository)
        {
            _loginRepository = loginRepository;
            _customerRepository = customerRepository;
        }
        
        public bool ValidateUser(string code, string password)
        {
            if (code == null || password == null) return false;
            var customer = _loginRepository.GetCustomer(code);
            return customer != null && customer.Password == password;
        }

        public Customer? AuthenticateUser(string code, string password)
        {
            if (code == null || password == null) return null;
            var customer = _loginRepository.GetCustomer(code);
            if (customer != null && customer.Password == password)
                return customer;
            return null;
        }

        public async Task<Customer> RegisterAsync(Customer customer)
        {
            return await _customerRepository.CreateCustomerAsync(customer);
        }
    }
}


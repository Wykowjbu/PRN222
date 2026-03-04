using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelManagementApp.Constants;
using TravelManagementApp.DTOs;
using TravelManagementApp.Models;
using TravelManagementApp.Services;

namespace TravelManagementApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService _service;
        private readonly ICustomerService _customerService;

        public LoginController(ILoginService service, ICustomerService customerService)
        {
            _service = service;
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Trips");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var customer = _service.AuthenticateUser(loginDTO.Code, loginDTO.Password);
            
            if (customer != null)
            {
                await SignInCustomer(customer);

                if (User.IsInRole(Roles.Admin))
                    return RedirectToAction("Index", "Home");
                
                return RedirectToAction("Index", "Trips");
            }
            
            ModelState.AddModelError("", "Sai code hoặc mật khẩu");
            return View(loginDTO);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Trips");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            // Kiểm tra Code trùng
            if (await _customerService.CodeExistsAsync(dto.Code))
            {
                ModelState.AddModelError("Code", "Mã Code này đã được sử dụng");
                return View(dto);
            }

            // Tạo customer mới
            var customer = new Customer
            {
                Code     = dto.Code,
                Fullname = dto.Fullname,
                Email    = dto.Email,
                Age      = dto.Age,
                Password = dto.Password
            };

            var created = await _service.RegisterAsync(customer);

            // Auto-login sau đăng ký
            await SignInCustomer(created);
            TempData["Toast"] = "Đăng ký thành công! Chào mừng bạn đến với Travel Center 🎉";
            return RedirectToAction("Index", "Trips");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Helper: sign in a customer and create the cookie
        private async Task SignInCustomer(Customer customer)
        {
            string role = customer.Email == AdminCredentials.AdminEmail
                ? Roles.Admin
                : Roles.Customer;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, customer.Customerid.ToString()),
                new Claim(ClaimTypes.Name, customer.Code),
                new Claim(ClaimTypes.Email, customer.Email ?? ""),
                new Claim(ClaimTypes.GivenName, customer.Fullname),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var props = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc   = DateTimeOffset.UtcNow.AddHours(2)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                props);
        }
    }
}


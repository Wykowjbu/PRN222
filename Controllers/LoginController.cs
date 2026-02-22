using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelManagementApp.Constants;
using TravelManagementApp.DTOs;
using TravelManagementApp.Services;

namespace TravelManagementApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService _service;

        public LoginController(ILoginService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var customer = _service.AuthenticateUser(loginDTO.Code, loginDTO.Password);
            
            if (customer != null)
            {
                // Xác định role dựa trên email
                string role = customer.Email == AdminCredentials.AdminEmail 
                    ? Roles.Admin 
                    : Roles.Customer;

                // Tạo claims cho user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, customer.Customerid.ToString()),
                    new Claim(ClaimTypes.Name, customer.Code),
                    new Claim(ClaimTypes.Email, customer.Email ?? ""),
                    new Claim(ClaimTypes.GivenName, customer.Fullname),
                    new Claim(ClaimTypes.Role, role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                // Redirect dựa trên role
                if (role == Roles.Admin)
                {
                    return RedirectToAction("Index", "Customers");
                }
                else
                {
                    return RedirectToAction("Index", "Trips");
                }
            }
            else
            {
                ModelState.AddModelError("", "Sai code hoặc mật khẩu");
            }
            return View(loginDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}

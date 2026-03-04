using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelManagementApp.Constants;
using TravelManagementApp.DTOs;
using TravelManagementApp.Services;

namespace TravelManagementApp.Controllers
{
    [Authorize(Policy = Policies.CustomerOrAdmin)]
    public class ProfileController : Controller
    {
        private readonly ICustomerService _customerService;

        public ProfileController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: /Profile/Index
        public async Task<IActionResult> Index()
        {
            var customerId = GetCurrentCustomerId();
            if (customerId == null) return RedirectToAction("Login", "Login");

            var customer = await _customerService.GetCustomerByIdAsync(customerId.Value);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // GET: /Profile/Edit
        public async Task<IActionResult> Edit()
        {
            var customerId = GetCurrentCustomerId();
            if (customerId == null) return RedirectToAction("Login", "Login");

            var customer = await _customerService.GetCustomerByIdAsync(customerId.Value);
            if (customer == null) return NotFound();

            var dto = new UpdateProfileDTO
            {
                Fullname = customer.Fullname,
                Email    = customer.Email,
                Age      = customer.Age
            };
            return View(dto);
        }

        // POST: /Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProfileDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var customerId = GetCurrentCustomerId();
            if (customerId == null) return RedirectToAction("Login", "Login");

            var updated = await _customerService.UpdateProfileAsync(
                customerId.Value, dto.Fullname, dto.Email, dto.Age);

            // Update claim GivenName in cookie
            await RefreshClaims(updated.Fullname, updated.Email ?? "");

            TempData["Toast"] = "Cập nhật thông tin thành công! ✅";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Profile/ChangePassword
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: /Profile/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var customerId = GetCurrentCustomerId();
            if (customerId == null) return RedirectToAction("Login", "Login");

            var (success, error) = await _customerService.ChangePasswordAsync(
                customerId.Value, dto.OldPassword, dto.NewPassword);

            if (!success)
            {
                ModelState.AddModelError("OldPassword", error ?? "Đổi mật khẩu thất bại");
                return View(dto);
            }

            TempData["Toast"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại. 🔒";
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Login");
        }

        // GET: /Profile/Settings
        public async Task<IActionResult> Settings()
        {
            var customerId = GetCurrentCustomerId();
            if (customerId == null) return RedirectToAction("Login", "Login");

            var customer = await _customerService.GetCustomerByIdAsync(customerId.Value);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // ─── Helpers ────────────────────────────────────────────────────

        private int? GetCurrentCustomerId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out int id) ? id : (int?)null;
        }

        private async Task RefreshClaims(string fullname, string email)
        {
            var customerId = GetCurrentCustomerId();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? Roles.Customer;
            var code = User.Identity?.Name ?? "";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, customerId?.ToString() ?? ""),
                new Claim(ClaimTypes.Name, code),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.GivenName, fullname),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var props = new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2) };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), props);
        }
    }
}

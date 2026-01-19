using LMS.Data;
using LMS.Models.Entities;
using LMS.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly LmsDbContext _db;
        private readonly IPasswordHasher<AdminAccount> _hasher;

        public AdminController(LmsDbContext db, IPasswordHasher<AdminAccount> hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
                return RedirectToAction("Index", "Dashboard");

            return View(new AdminLoginVM());
        }


        [HttpPost]
        public async Task<IActionResult> Login(AdminLoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var admin = _db.AdminAccount.FirstOrDefault(x => x.Username == vm.Username);
            if (admin == null)
            {
                vm.Error = "Sai tài khoản hoặc mật khẩu.";
                return View(vm);
            }

            var ok = _hasher.VerifyHashedPassword(admin, admin.PasswordHash, vm.Password);
            if (ok == PasswordVerificationResult.Failed)
            {
                vm.Error = "Sai tài khoản hoặc mật khẩu.";
                return View(vm);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, admin.Username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("AdminId", admin.AdminId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            var props = new AuthenticationProperties
            {
                IsPersistent = true,                 
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                props
            );

            TempData["success"] = "Đăng nhập thành công!";
            return RedirectToAction("Index", "Dashboard");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["success"] = "Đã đăng xuất.";
            return RedirectToAction("Index", "Landing");
        }

        public IActionResult AccessDenied() => View();
    }
}
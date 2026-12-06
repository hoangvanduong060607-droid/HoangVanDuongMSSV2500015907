using Microsoft.AspNetCore.Mvc;
using VietLegacy.Models;
using VietLegacy.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
namespace VietLegacy.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbVietLegacyContext _context;

        public AccountController(DbVietLegacyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Home/DangNhap.cshtml", new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Home/DangNhap.cshtml", model);
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username.Trim());

            if (user == null)
            {
                ModelState.AddModelError("Username", "Tài khoản không tồn tại");
                return View("~/Views/Home/DangNhap.cshtml", model);
            }

            if (user.Password != model.Password.Trim())
            {
                ModelState.AddModelError("Password", "Mật khẩu không đúng");
                return View("~/Views/Home/DangNhap.cshtml", model);
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username ?? user.Email),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim("UserId", user.Id.ToString()),
        new Claim("IsAdmin", user.IsAdmin.ToString())
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Trangchu", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Trangchu", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Views/Home/DangKy.cshtml", new RegisterViewModel());
        }
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Home/DangKy.cshtml", model);
            }

            var email = model.Email.Trim();
            var username = model.Username.Trim();

            if (_context.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View("~/Views/Home/DangKy.cshtml", model);
            }

            if (_context.Users.Any(u => u.Username == username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                return View("~/Views/Home/DangKy.cshtml", model);
            }

            var user = new User
            {
                Email = email,
                Phone = model.Phone.Replace(" ", ""),
                Username = username,
                FullName = username,
                Password = model.Password,
                IsAdmin = false,
                RegisterDay = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Trangchu", "Home");
        }
    }
}

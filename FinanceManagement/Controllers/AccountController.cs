using FinanceManagement.Data;
using FinanceManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly FinanceDbContext context;

        public AccountController(FinanceDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string Email,string Password)
        {
            if(string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError("", "Email and password are required.");
            }

            var user = await context.users.FirstOrDefaultAsync(u => u.Email == Email &&  u.PasswordHash == Password);

            if(user == null)
            {
                ModelState.AddModelError("", "Invalid email or Password");
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName ?? "");

            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user)
        {
            if(!ModelState.IsValid)
            {
                return View(user);
            }

            var existingUser = context.users.FirstOrDefault(u => u.Email == user.Email);

            if(existingUser != null)
            {
                ModelState.AddModelError("", "Email already registered.");
                return View(user);
            }

            user.Role = "User";

            context.users.Add(user);
            await context.SaveChangesAsync();

            return RedirectToAction("Login");
        }
    }
}

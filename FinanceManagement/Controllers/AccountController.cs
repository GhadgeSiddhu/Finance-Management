using FinanceManagement.Data;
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
    }
}

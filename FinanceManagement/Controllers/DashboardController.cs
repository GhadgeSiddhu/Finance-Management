using FinanceManagement.Data;
using FinanceManagement.Models;
using FinanceManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ITransaction transaction;
        private readonly FinanceDbContext context;

        public DashboardController( ITransaction transaction, FinanceDbContext context) 
        {
            this.transaction = transaction;
            this.context = context;
        }
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var transaction = await context.transactions.Include(t => t.Category).Where(t => t.UserId == userId).ToListAsync();

            decimal totalIncome = transaction.Where(t => t.Category.Type == "Income").Sum(t => t.Amount);
            decimal totalExpense = transaction.Where(t => t.Category.Type == "Expense").Sum(t => t.Amount);


            var vm = new Dashboard
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
            };
                

            return View(vm);
        }
    }
}

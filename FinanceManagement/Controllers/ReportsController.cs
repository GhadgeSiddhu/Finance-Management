using FinanceManagement.Data;
using FinanceManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Controllers
{
    public class ReportsController : Controller
    {
        private readonly FinanceDbContext context;

        public ReportsController(FinanceDbContext context)
        {
            this.context = context;
        }

        public IActionResult MonthlyReport()
        {
            MonthlyReportVM vm = new MonthlyReportVM();
            return View(vm);
        }

        [HttpPost]
        public IActionResult MonthlyReport(MonthlyReportVM vm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if(userId == null)
            {
                return RedirectToAction("Index", "Account");
            }

            var transactions = context.transactions.Include(t => t.Category)
            .Where(t => t.UserId == userId.Value && t.TransactionDate.Month == vm.Month && t.TransactionDate.Year == vm.Year).ToList();

            vm.Transactions = transactions;

            vm.TotalIncome = transactions.Where(t => t.Category.Type == "Income").Sum(t => t.Amount);

            vm.TotalExpense = transactions.Where(t => t.Category.Type == "Expense").Sum(t => t.Amount);

            vm.Balance = vm.TotalIncome - vm.TotalExpense;

            return View(vm);
                
        }
    }
}

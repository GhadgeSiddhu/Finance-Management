using FinanceManagement.Data;
using FinanceManagement.Models;
using FinanceManagement.Repositories;
using FinanceManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace FinanceManagement.Controllers
{
    public class TransactionController : Controller
    {

        private readonly ITransaction transaction;
        private readonly ICategory category;
        private readonly TransactionDAL transactionDal;
        private readonly FinanceDbContext context;

        public TransactionController(ITransaction transaction, ICategory category, TransactionDAL transactionDal, FinanceDbContext context)
        {
            this.transaction = transaction;
            this.category = category;
            this.transactionDal = transactionDal;
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var data = await transaction.GetAllAsync(userId.Value);
            return View(data);
        }

 


        [HttpGet]
        public async Task<IActionResult> Create(string from)
        {
            

            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var categories = await context.categories.Where(c => c.UserId == userId).ToListAsync();



            var vm = new TransactionCreateVM
            {
                Date = DateTime.Today,
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name
                }).ToList(),

                From = from
            };

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionCreateVM model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }



            if (!ModelState.IsValid)
            {
                model.Categories = await context.categories
                    .Where(c => c.UserId == userId)
                    .Select(c => new SelectListItem
                    {
                        Value = c.CategoryId.ToString(),
                        Text = c.Name
                    }).ToListAsync();

                return View(model);
            }

            var transaction = new Transaction
            {
                Amount = model.Amount.Value,
                Description = model.Description,
                TransactionDate = model.Date,
                CategoryId = model.CategoryId,
                UserId = userId.Value
            };

            context.transactions.Add(transaction);
            await context.SaveChangesAsync();

            TempData["success"] = "Transaction added successfully";
            return RedirectToAction("Index");
        }

    }
}



       

       







           


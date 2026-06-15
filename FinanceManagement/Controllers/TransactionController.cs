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
        public async Task<IActionResult> Create(string type, string from)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var categoriesQuery = context.categories.Where(c => c.UserId == userId);

            if(!String.IsNullOrEmpty(type))
            {
                categoriesQuery = categoriesQuery.Where(c => c.Type == type);
            }

            var categories = await categoriesQuery.ToListAsync();

            var vm = new TransactionCreateVM
            {
                Date = DateTime.Today,
                From = from,
                Type = type,   
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name
                }).ToList()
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

            // If validation fails, reload categories
            if (!ModelState.IsValid)
            {
                model.Categories = await context.categories
                    .Where(c => c.UserId == userId && c.Type == model.TransactionType)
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

















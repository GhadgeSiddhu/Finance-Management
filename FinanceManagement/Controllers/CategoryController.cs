using FinanceManagement.Data;
using FinanceManagement.Models;
using FinanceManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategory category;
        private readonly FinanceDbContext context;

        public CategoryController(ICategory category, FinanceDbContext context)
        {
            this.category = category;
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if(userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var categories = await category.GetCategoriesAsync(userId.Value);
            return View(categories);
        }

        public async Task<IActionResult> Details(int Id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if(userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var category = await context.categories.SingleOrDefaultAsync(c => c.CategoryId == Id && c.UserId == userId);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if(ModelState.IsValid)
            {
                model.UserId = userId.Value;
                await category.AddAsync(model);
                TempData["Message"] = "Category created successfully..";
                return RedirectToAction(nameof(Index));
            }
            
            return View(model);
        }
       

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var Cid = await category.GetByIdAsync(id);
            if(Cid == null)
            {
                return NotFound();
            }
            return View(Cid);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Category model)
        {
            if(ModelState.IsValid)
            {
                if(id != model.CategoryId)
                {
                    return BadRequest();
                }
                else
                {
                    await category.UpdateAsync(model);
                    TempData["Message"] = "Category added successfully";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }

          

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await context.categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if(category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            var hasTransaction = await context.transactions.AnyAsync(t => t.CategoryId == id);

            if(hasTransaction)
            {
                TempData["Error"] = "Cannot delete category becouse transactions are associated with it.";
                return RedirectToAction(nameof(Index));
            }

            var category = await context.categories.FindAsync(id);

            if(category != null)
            {
                context.categories.Remove(category);
                await context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

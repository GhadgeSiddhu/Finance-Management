using FinanceManagement.Data;
using FinanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Repositories
{
    public class CategoryDAL : ICategory
    {
        private readonly FinanceDbContext context;

        public CategoryDAL(FinanceDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync(int userId)
        {
            return await context.categories.Where(c => c.UserId == userId).ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            var Id = await context.categories.FindAsync(id);
            if (Id == null)
            {
                throw new Exception("Category is not found");
            }
            return Id;
        }

        public async Task AddAsync(Category category)
        {
            await context.categories.AddAsync(category);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            var existingCategory = await context.categories.FirstOrDefaultAsync(c => c.CategoryId == category.CategoryId);
            if(existingCategory != null)
            {
                existingCategory.Name = category.Name;
                existingCategory.Type = category.Type;
                await context.SaveChangesAsync();
            }
        }
          
            
            

        public async Task DeleteAsync(int id)
        {
            var category = await context.categories.FindAsync(id);
            if(category != null)
            {
                context.categories.Remove(category);
                await context.SaveChangesAsync();
            }
            
        }
    }
}

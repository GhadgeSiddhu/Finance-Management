using FinanceManagement.Models;

namespace FinanceManagement.Repositories
{
    public interface ICategory
    {
        Task<List<Category>> GetCategoriesAsync(int userId);
        Task<Category> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);


    }
}

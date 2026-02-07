using FinanceManagement.Models;
namespace FinanceManagement.Repositories
{
    public interface ITransaction
    {
        Task<List<Transaction>> GetAllAsync(int userId);
        Task<Transaction> GetByIdAsync(int id);
        Task AddAsync(Transaction transaction);
        Task UpdateAsync(Transaction transaction);
        Task DeleteAsync(int id);
    }
}

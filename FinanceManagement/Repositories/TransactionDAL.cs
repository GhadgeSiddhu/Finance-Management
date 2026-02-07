using FinanceManagement.Data;
using FinanceManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace FinanceManagement.Repositories
{
    public class TransactionDAL : ITransaction
    {
        private readonly FinanceDbContext context;

        public TransactionDAL(FinanceDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Transaction>> GetAllAsync(int userId)
        {
            return await context.transactions.Where(t => t.UserId == userId).Include(t => t.Category).ToListAsync();
        }

        public async Task<Transaction> GetByIdAsync(int id)
        {
            var Id = await context.transactions.FindAsync(id);
            if(Id == null)
            {
                throw new Exception("Id is not Found");
            }
            return Id;
        }

        public async Task AddAsync(Transaction transaction)
        {
            context.transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Transaction transaction)
        {
            context.transactions.Update(transaction);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var transaction = await context.transactions.FindAsync(id);
            if(transaction != null)
            {
                context.transactions.Remove(transaction);
                await context.SaveChangesAsync();
            }
           
        }
    }
}

using FinanceManagement.Models;
namespace FinanceManagement.ViewModels
{
    public class MonthlyReportVM
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public List<Transaction>? Transactions { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance { get; set; }

    }
}



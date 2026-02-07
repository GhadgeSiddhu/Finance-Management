namespace FinanceManagement.Models
{
    public class Dashboard
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }

        public decimal Balance
        {
            get { return TotalIncome - TotalExpense; }
        }
    }
}

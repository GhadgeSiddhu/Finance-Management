using System.ComponentModel.DataAnnotations.Schema;
namespace FinanceManagement.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }

       
        public decimal Amount { get; set; }
        public string? Description { get; set; }

        [Column("Date")]
        public DateTime TransactionDate { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}

     

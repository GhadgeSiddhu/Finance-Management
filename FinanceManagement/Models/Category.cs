using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace FinanceManagement.Models
{
    public class Category
    {

        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage ="Name Required")]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required(ErrorMessage ="Type is required")]
        public string? Type { get; set; }
       
        public int UserId { get; set; }
        public User? User { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
    }
}

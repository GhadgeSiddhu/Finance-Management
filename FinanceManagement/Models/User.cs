using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace FinanceManagement.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required,EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? PasswordHash { get; set; }
        public string? Role { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
        public ICollection<Category>? Categories { get; set; }
    }
}

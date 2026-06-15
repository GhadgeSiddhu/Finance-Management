using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FinanceManagement.ViewModels
{
    public class TransactionCreateVM
    {
        [Required(ErrorMessage="Please enter amount")]
        [Range(1, double.MaxValue,ErrorMessage ="Amount must be greater than zero")]
        public decimal? Amount { get; set; }
        public string? Description { get; set; }

        [Required(ErrorMessage ="Please select the date")]
        public DateTime Date { get; set; }

        public string? TransactionType { get; set; }

        [Required(ErrorMessage ="Please select category")]
        [Range(1, double.MaxValue, ErrorMessage ="Please select valid category")]
        public int CategoryId { get; set; }

        public string? From { get; set; }

        public string? Type { get; set; }

        // For dropdown
        public List<SelectListItem>? Categories { get; set; }
    }
}

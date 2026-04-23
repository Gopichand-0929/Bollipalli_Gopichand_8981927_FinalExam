using System.ComponentModel.DataAnnotations;

namespace Bollipalli_Gopichand_8981927_FinalExam.ViewModels
{
    public class TransactionViewModel
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public decimal CurrentBalance { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }
}
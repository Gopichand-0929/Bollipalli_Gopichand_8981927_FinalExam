using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bollipalli_Gopichand_8981927_FinalExam.API.Models
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        [Required]
        [RegularExpression(@"^ACC-\d{5}$", ErrorMessage = "Account number must be in format ACC-XXXXX")]
        public string AccountNumber { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Balance must be 0 or more")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        [Required]
        public AccountType AccountType { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<Transaction>? Transactions { get; set; }
    }
}
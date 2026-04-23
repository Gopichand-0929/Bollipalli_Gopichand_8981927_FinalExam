using System.ComponentModel.DataAnnotations;

namespace Bollipalli_Gopichand_8981927_FinalExam.API.DTOs
{
    public class WithdrawRequest
    {
        [Required]
        public int AccountId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
    }
}
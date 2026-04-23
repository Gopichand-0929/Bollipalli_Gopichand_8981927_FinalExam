namespace Bollipalli_Gopichand_8981927_FinalExam.API.DTOs
{
    public class BalanceResponse
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }
}
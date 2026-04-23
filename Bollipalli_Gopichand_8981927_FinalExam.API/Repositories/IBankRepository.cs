using Bollipalli_Gopichand_8981927_FinalExam.API.Models;

namespace Bollipalli_Gopichand_8981927_FinalExam.API.Repositories
{
    public interface IBankRepository
    {
        List<Account> GetAllAccounts();
        Account? GetAccountById(int accountId);
        List<Transaction> GetTransactionsByAccountId(int accountId);
        bool Deposit(int accountId, decimal amount, string? description);
        (bool Success, string Message, decimal CurrentBalance) Withdraw(int accountId, decimal amount, string? description);
    }
}
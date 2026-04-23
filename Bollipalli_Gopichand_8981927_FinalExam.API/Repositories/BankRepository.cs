using Bollipalli_Gopichand_8981927_FinalExam.API.Data;
using Bollipalli_Gopichand_8981927_FinalExam.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Bollipalli_Gopichand_8981927_FinalExam.API.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly BankingDbContext _context;

        public BankRepository(BankingDbContext context)
        {
            _context = context;
        }

        public List<Account> GetAllAccounts()
        {
            return _context.Accounts.Include(a => a.Customer).ToList();
        }

        public Account? GetAccountById(int accountId)
        {
            return _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefault(a => a.AccountId == accountId);
        }

        public List<Transaction> GetTransactionsByAccountId(int accountId)
        {
            return _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }

        public bool Deposit(int accountId, decimal amount, string? description)
        {
            if (amount <= 0) return false;

            var account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (account == null) return false;

            account.Balance += amount;

            var transaction = new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Deposit,
                TransactionDate = DateTime.Now,
                Description = description
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return true;
        }

        public (bool Success, string Message, decimal CurrentBalance) Withdraw(int accountId, decimal amount, string? description)
        {
            if (amount <= 0)
                return (false, "Amount must be greater than zero", 0);

            var account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (account == null)
                return (false, "Account not found", 0);

            if (amount > account.Balance)
                return (false, "Insufficient funds", account.Balance);

            account.Balance -= amount;

            var transaction = new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Withdrawal,
                TransactionDate = DateTime.Now,
                Description = description
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return (true, "Withdrawal successful", account.Balance);
        }
    }
}
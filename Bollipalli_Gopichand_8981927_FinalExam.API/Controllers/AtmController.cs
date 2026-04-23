using Bollipalli_Gopichand_8981927_FinalExam.API.DTOs;
using Bollipalli_Gopichand_8981927_FinalExam.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Bollipalli_Gopichand_8981927_FinalExam.API.Controllers
{
    [ApiController]
    [Route("api/atm")]
    public class AtmController : ControllerBase
    {
        private readonly IBankRepository _repository;

        public AtmController(IBankRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("balance/{accountId}")]
        public IActionResult GetBalance(int accountId)
        {
            var account = _repository.GetAccountById(accountId);

            if (account == null)
                return NotFound(new { error = "Account not found" });

            return Ok(new BalanceResponse
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance
            });
        }

        [HttpPost("deposit")]
        public IActionResult Deposit([FromBody] DepositRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var account = _repository.GetAccountById(request.AccountId);
            if (account == null)
                return NotFound(new { error = "Account not found" });

            if (request.Amount <= 0)
                return BadRequest(new { error = "Amount must be greater than zero" });

            var result = _repository.Deposit(request.AccountId, request.Amount, "ATM Deposit");
            if (!result)
                return BadRequest(new { error = "Invalid data" });

            var updated = _repository.GetAccountById(request.AccountId);

            return Ok(new
            {
                message = "Deposit successful",
                newBalance = updated!.Balance
            });
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] WithdrawRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var account = _repository.GetAccountById(request.AccountId);
            if (account == null)
                return NotFound(new { error = "Account not found" });

            if (request.Amount <= 0)
                return BadRequest(new { error = "Amount must be greater than zero" });

            var result = _repository.Withdraw(request.AccountId, request.Amount, "ATM Withdrawal");

            if (!result.Success)
            {
                if (result.Message == "Insufficient funds")
                {
                    return BadRequest(new
                    {
                        error = "Insufficient funds",
                        currentBalance = result.CurrentBalance
                    });
                }

                return BadRequest(new { error = result.Message });
            }

            return Ok(new
            {
                message = "Withdrawal successful",
                newBalance = result.CurrentBalance
            });
        }

        [HttpGet("transactions/{accountId}")]
        public IActionResult GetTransactions(int accountId)
        {
            var account = _repository.GetAccountById(accountId);
            if (account == null)
                return NotFound(new { error = "Account not found" });

            var transactions = _repository.GetTransactionsByAccountId(accountId)
                .Select(t => new TransactionResponse
                {
                    TransactionId = t.TransactionId,
                    Amount = t.Amount,
                    TransactionType = t.TransactionType.ToString(),
                    TransactionDate = t.TransactionDate,
                    Description = t.Description
                })
                .ToList();

            return Ok(transactions);
        }
    }
}
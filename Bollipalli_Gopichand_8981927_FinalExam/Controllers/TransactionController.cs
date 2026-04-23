using Bollipalli_Gopichand_8981927_FinalExam.Repositories;
using Bollipalli_Gopichand_8981927_FinalExam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bollipalli_Gopichand_8981927_FinalExam.Controllers
{
    public class TransactionController : Controller
    {
        private readonly IBankRepository _repository;

        public TransactionController(IBankRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Deposit(int accountId)
        {
            var account = _repository.GetAccountById(accountId);
            if (account == null) return NotFound();

            var vm = new TransactionViewModel
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                CurrentBalance = account.Balance
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Deposit(TransactionViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            bool result = _repository.Deposit(vm.AccountId, vm.Amount, vm.Description);

            if (result)
            {
                TempData["Success"] = "Deposit successful";
                return RedirectToAction("Details", "Account", new { id = vm.AccountId });
            }

            TempData["Error"] = "Deposit failed";
            return View(vm);
        }

        [HttpGet]
        public IActionResult Withdraw(int accountId)
        {
            var account = _repository.GetAccountById(accountId);
            if (account == null) return NotFound();

            var vm = new TransactionViewModel
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                CurrentBalance = account.Balance
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Withdraw(TransactionViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var result = _repository.Withdraw(vm.AccountId, vm.Amount, vm.Description);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Details", "Account", new { id = vm.AccountId });
            }

            TempData["Error"] = result.Message;
            vm.CurrentBalance = result.CurrentBalance > 0 ? result.CurrentBalance : vm.CurrentBalance;

            return View(vm);
        }

        [HttpGet]
        public IActionResult History(int accountId)
        {
            var account = _repository.GetAccountById(accountId);
            if (account == null) return NotFound();

            ViewBag.Account = account;
            var transactions = _repository.GetTransactionsByAccountId(accountId);

            return View(transactions);
        }
    }
}
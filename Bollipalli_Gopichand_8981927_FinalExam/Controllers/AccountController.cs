using Bollipalli_Gopichand_8981927_FinalExam.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Bollipalli_Gopichand_8981927_FinalExam.Controllers
{
    public class AccountController : Controller
    {
        private readonly IBankRepository _repository;

        public AccountController(IBankRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var accounts = _repository.GetAllAccounts();
            return View(accounts);
        }

        public IActionResult Details(int id)
        {
            var account = _repository.GetAccountById(id);

            if (account == null)
                return NotFound();

            return View(account);
        }
    }
}
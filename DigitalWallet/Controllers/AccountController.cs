using DigitalWallet.BL;
using DigitalWallet.DA.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace DigitalWallet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _accountService;

        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("{PageNo}/{PageSize}")]
        public async Task<IActionResult> GetAccounts(int PageNo, int PageSize)
        {
           
            var lst = await _accountService.AccountListsAsync(PageNo, PageSize);
            Log.Information("test");
            return Ok(lst);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount(AccountCreateRequestModel request)
        {
            var newAccount = await _accountService.CreateAccount(request);
            return Ok(newAccount);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAccount(int id, AccountUpdateRequestModel request)
        {
            if (id == 0)
                return NotFound("Invalid account id");

            request.AccountId = id;

            var updated = await _accountService.UpdateAccount(request);
            return Ok(updated);
        }
    }
}

using DigitalWallet.DA;
using DigitalWallet.DA.Model;
using DigitalWallet.Database.AppDbContextModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.BL
{
    public class AccountService
    {
        private readonly AccountDA _accountDA;

        public AccountService(AccountDA accountDA)
        {
            _accountDA = accountDA;
        }

        public async Task<List<TblAccount>> AccountListsAsync(int PageNo, int PageSize)
        {
            if (PageNo <= 0)
                throw new Exception("PageNo cannot be zero");

            if (PageSize <= 0)
                throw new Exception("PageSize cannot be zero");

            return await _accountDA.AccountListsAsync(PageNo, PageSize);
        }

        public async Task<int> CreateAccount(AccountCreateRequestModel request)
        {
            if (request == null)
                throw new Exception("Request cannot be null");

            if (request.CustomerId <= 0)
                throw new Exception("Invalid Customer Id");

            if (string.IsNullOrWhiteSpace(request.AccountNumber))
                throw new Exception("Account number is required");

            if (string.IsNullOrWhiteSpace(request.AccountType))
                throw new Exception("Account type is required");

            if (request.Balance < 0)
                throw new Exception("Balance cannot be negative");

            return await _accountDA.CreateAccount(request);
        }

        public async Task<int> UpdateAccount(AccountUpdateRequestModel request)
        {
            if (request.AccountId <= 0)
                throw new Exception("Invalid account Id");

            if (string.IsNullOrWhiteSpace(request.AccountType))
                throw new Exception("Account Type cannot be empty");

            if (request.Balance < 0)
                throw new Exception("Balance cannot be negative");

            return await _accountDA.UpdateAccount(request);
        }
    }
}

using DigitalWallet.DA.Model;
using DigitalWallet.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.DA
{
    public class AccountDA
    {
        private readonly AppDbContext _db;

        public AccountDA(AppDbContext db)
        {
            _db = db;
        }

        private IQueryable<TblAccount> AccountQuery()
        {
            return _db.TblAccounts.Where(x => x.IsDelete == false);
        }

        public async Task<List<TblAccount>> AccountListsAsync(int PageNo, int PageSize)
        {
            var lst = await AccountQuery()
                .Skip((PageNo - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return lst;
        }

        public async Task<int> CreateAccount(AccountCreateRequestModel request)
        {
            bool accNoExists = await _db.TblAccounts
                .AnyAsync(x => x.AccountNumber == request.AccountNumber);

            if (accNoExists)
                throw new Exception("Account number already exists");

            var account = new TblAccount()
            {
                CustomerId = request.CustomerId,
                AccountNumber = request.AccountNumber,
                AccountType = request.AccountType,
                Balance = request.Balance,
                CreatedAt = DateTime.UtcNow,
                IsDelete = false
            };

            await _db.TblAccounts.AddAsync(account);
            var result = await _db.SaveChangesAsync();
            return result;
        }

        public async Task<int> UpdateAccount(AccountUpdateRequestModel request)
        {
            var updateAcc = await AccountQuery()
                .FirstOrDefaultAsync(x => x.AccountId == request.AccountId);

            if (updateAcc is null)
                throw new Exception("No data found");

            updateAcc.AccountType = request.AccountType;
            updateAcc.Balance = request.Balance;

            var result = await _db.SaveChangesAsync();
            return result;
        }
    }
}
    


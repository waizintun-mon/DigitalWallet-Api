using DigitalWallet.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.DA
{
    public class TransitionDA
    {
        private readonly AppDbContext _db;

        public TransitionDA(AppDbContext db)
        {
            _db = db;
        }

        private IQueryable<TblTransition> TransitionQuery()
        {
            return _db.TblTransitions.AsQueryable();
        }

        public async Task<List<TblTransition>> TransitionListAsync(int PageNo, int PageSize)
        {
            return await TransitionQuery()
                .OrderByDescending(x => x.TransitionDate)
                .Skip((PageNo - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<int> CreateTransition(TblTransition transition)
        {
            await _db.TblTransitions.AddAsync(transition);
            return await _db.SaveChangesAsync();
        }

        public async Task<TblAccount?> GetAccountById(int accountId)
        {
            return await _db.TblAccounts.FirstOrDefaultAsync(x => x.AccountId == accountId);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}

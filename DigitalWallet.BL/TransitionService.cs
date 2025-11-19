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
    public class TransitionService
    {
        private readonly TransitionDA _transitionDA;

        public TransitionService(TransitionDA transitionDA)
        {
            _transitionDA = transitionDA;
        }

        public async Task<List<TblTransition>> TransitionListAsync(int PageNo, int PageSize)
        {
            if (PageNo <= 0) throw new Exception("PageNo cannot be zero");
            if (PageSize <= 0) throw new Exception("PageSize cannot be zero");

            return await _transitionDA.TransitionListAsync(PageNo, PageSize);
        }

        public async Task<int> CreateTransition(TransitionCreateRequestModel request)
        {
            if (request == null)
                throw new Exception("Request cannot be null");

            if (request.AccountId <= 0)
                throw new Exception("Invalid Account Id");

            if (request.Amount <= 0)
                throw new Exception("Amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(request.TransitionType))
                throw new Exception("Transition type is required");

            var account = await _transitionDA.GetAccountById(request.AccountId);
            if (account == null)
                throw new Exception("Account not found");

           
            if (request.TransitionType.ToLower() == "deposit")
            {
                account.Balance += request.Amount;
            }
            else if (request.TransitionType.ToLower() == "withdraw")
            {
                if (account.Balance < request.Amount)
                    throw new Exception("Insufficient balance");

                account.Balance -= request.Amount;
            }
            else
            {
                throw new Exception("Invalid transition type");
            }

            
            var transition = new TblTransition()
            {
                AccountId = request.AccountId,
                TransitionType = request.TransitionType,
                Amount = request.Amount,
                TransitionDate = DateTime.UtcNow,
                Description = request.Description ?? ""
            };

            await _transitionDA.CreateTransition(transition);
            return await _transitionDA.SaveChangesAsync();
        }
    }
}

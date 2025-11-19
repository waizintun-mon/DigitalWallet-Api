using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.DA.Model
{
    public class AccountUpdateRequestModel
    {

        public int AccountId { get; set; }
        public string AccountType { get; set; } = null!;
        public decimal Balance { get; set; }
    }
}

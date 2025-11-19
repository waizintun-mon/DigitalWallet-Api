using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.DA.Model
{
     public class TransitionCreateRequestModel
    {
        public int AccountId { get; set; }
        public string TransitionType { get; set; } = null!; 
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}

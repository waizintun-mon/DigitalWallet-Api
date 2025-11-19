using System;
using System.Collections.Generic;

namespace DigitalWallet.Database.AppDbContextModels;

public partial class TblTransition
{
    public int TransitionId { get; set; }

    public int AccountId { get; set; }

    public string TransitionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime TransitionDate { get; set; }

    public string Description { get; set; } = null!;
}

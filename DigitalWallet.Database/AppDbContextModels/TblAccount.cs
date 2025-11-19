using System;
using System.Collections.Generic;

namespace DigitalWallet.Database.AppDbContextModels;

public partial class TblAccount
{
    public int AccountId { get; set; }

    public int CustomerId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public string AccountType { get; set; } = null!;

    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsDelete { get; set; }
}

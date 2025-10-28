using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class AccountBalance
{
    public int Id { get; set; }

    public int ReconciliationId { get; set; }

    public int AccountId { get; set; }

    public decimal Balance { get; set; }

    public decimal? ExchangeRate { get; set; }

    public decimal? Withdrawals { get; set; }

    public decimal? Deposits { get; set; }

    public virtual Account? Account { get; set; } = null!;

    public virtual Reconciliation Reconciliation { get; set; } = null!;
}

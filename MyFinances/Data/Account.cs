using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class Account
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsForeignCurrency { get; set; }

    public bool HasMarketChange { get; set; }

    public DateOnly OpeningDay { get; set; }

    public DateOnly? ClosingDay { get; set; }

    public virtual ICollection<AccountBalance> AccountBalances { get; set; } = new List<AccountBalance>();
}

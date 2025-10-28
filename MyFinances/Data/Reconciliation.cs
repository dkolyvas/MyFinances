using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class Reconciliation
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public virtual ICollection<AccountBalance> AccountBalances { get; set; } = new List<AccountBalance>();
}

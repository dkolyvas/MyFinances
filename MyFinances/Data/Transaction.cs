using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class Transaction
{
    public long Id { get; set; }

    public int CategoryId { get; set; }

    public DateOnly Date { get; set; }

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Comments { get; set; }

    public virtual ExpenseRevenueCategory Category { get; set; } = null!;
}

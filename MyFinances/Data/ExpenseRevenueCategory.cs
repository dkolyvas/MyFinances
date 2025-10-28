using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class ExpenseRevenueCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsExpense { get; set; }

    public virtual ICollection<BudgetExpense> BudgetExpenses { get; set; } = new List<BudgetExpense>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class BudgetExpense
{
    public int Id { get; set; }

    public int BudgetId { get; set; }

    public int ExpenseCategoryId { get; set; }

    public decimal? EstimatedValue { get; set; }

    public virtual Budget Budget { get; set; } = null!;

    public virtual ExpenseRevenueCategory ExpenseCategory { get; set; } = null!;
}

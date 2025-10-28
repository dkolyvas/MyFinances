using System;
using System.Collections.Generic;

namespace MyFinances.Data;

public partial class Budget
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual ICollection<BudgetExpense> BudgetExpenses { get; set; } = new List<BudgetExpense>();
}

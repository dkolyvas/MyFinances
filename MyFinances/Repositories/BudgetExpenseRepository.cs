using MyFinances.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class BudgetExpenseRepository : BaseRepository<BudgetExpense>
    {
        public BudgetExpenseRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public void DeleteRange(List<int> ids)
        {
            List<BudgetExpense> budgetExpenses = _dbContext.BudgetExpenses.Where( be => ids.Contains(be.Id ) ).ToList();
            if(budgetExpenses.Count >0)    _dbContext.RemoveRange(budgetExpenses);
        }
    }
}

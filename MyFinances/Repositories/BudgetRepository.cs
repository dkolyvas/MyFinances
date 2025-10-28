using Microsoft.EntityFrameworkCore;
using MyFinances.Data;
using MyFinances.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class BudgetRepository : BaseRepository<Budget>
    {
        public BudgetRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public override Budget? FindById(long id)
        {
            var result = _dbContext.Budgets.Include(b => b.BudgetExpenses).ThenInclude(be => be.ExpenseCategory)
                .Where(b => b.Id == id).FirstOrDefault();
            if (result == null) throw new EntityNotFoundException("Budget");
            return result;
        }

        public override List<Budget> GetAll()
        {
            return  _dbContext.Budgets.OrderBy( b => b.StartDate).ToList();
        }

        public void DeleteBudget(int id)
        {
            var budget = _dbContext.Budgets.Include(b => b.BudgetExpenses).Where(b => b.Id == id).FirstOrDefault();
            if (budget == null) throw new EntityNotFoundException("Budget");
            _dbContext.RemoveRange(budget.BudgetExpenses);
            _dbContext.Remove(budget);
        }
    }
}

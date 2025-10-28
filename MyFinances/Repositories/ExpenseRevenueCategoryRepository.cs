using MyFinances.Data;
using MyFinances.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class ExpenseRevenueCategoryRepository : BaseRepository<ExpenseRevenueCategory>
    {
        public ExpenseRevenueCategoryRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public void DeleteCategory(int id)
        {
            var category = _dbContext.ExpenseRevenueCategories.Find(id);
            if (category == null) throw new EntryPointNotFoundException("Cateogory");
            if(_dbContext.Transactions.Where(t =>t.CategoryId == id).Count() > 0)
            {
               throw new  DeleteFailureException("We couldn't delete the requested category as there are associated transaction with it");
            }
            _dbContext.ExpenseRevenueCategories.Remove(category);
        }

        public List<ExpenseRevenueCategory> GetExpenseCategories()
        {
            return _dbContext.ExpenseRevenueCategories.Where(c => c.IsExpense).ToList();
        }
    }
}

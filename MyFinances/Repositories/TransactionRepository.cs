using Microsoft.EntityFrameworkCore;
using MyFinances.Data;
using MyFinances.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class TransactionRepository : BaseRepository<Transaction>
    {
        public TransactionRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public void DeleteRange(List<long> ids)
        {
            List<Transaction> items = _dbContext.Transactions.Where( t => ids.Contains(t.Id) ).ToList();
            _dbContext.Transactions.RemoveRange(items);
        }

        public List<Transaction> FindPeriodTransactions(DateOnly startDate, DateOnly endDate)
        {
            return _dbContext.Transactions.Where( t=> t.Date >= startDate && t.Date <= endDate ).OrderBy(t=>t.Date).ToList();
        }

        public List<Transaction> FindPeriodTransactions(DateOnly startDate, DateOnly endDate, int categoryId)
        {
            return _dbContext.Transactions.Where(t => t.Date >= startDate && t.Date <= endDate && t.CategoryId == categoryId)
                .OrderBy(t=>t.Date).ToList();
        }

        public List<AggregateSum> GetTransactionAggregations(DateOnly startDate, DateOnly endDate)
        {
            return _dbContext.Transactions.Where(t => t.Date >= startDate && t.Date <= endDate)
                .Include(t => t.Category).GroupBy(t => new { categoryId = t.CategoryId, categoryName = t.Category.Name, isExpense = t.Category.IsExpense })
                .Select(tt => new AggregateSum
                {
                    CategoryId = tt.Key.categoryId,
                    CategoryName = tt.Key.categoryName,
                    Sum = tt.Sum(t => t.Amount),
                    IsExpense = tt.Key.isExpense
                })
                .ToList();
                    
        }

        public decimal GetTransactionSumForPeriod(DateOnly startDate, DateOnly endDate)
        {
            return _dbContext.Transactions.Where(t => t.Date >= startDate && t.Date <= endDate)
                .Include(t => t.Category).Sum(t => t.Amount * (t.Category.IsExpense ? -1 : 1));
        }
    }
}

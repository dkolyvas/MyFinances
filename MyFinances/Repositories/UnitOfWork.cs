using MyFinances.Data;
using MyFinances.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private MyfinancesContext _context;

        public UnitOfWork(MyfinancesContext context)
        {
            _context = context;
        }

        

        public BudgetRepository BudgetRepository => new BudgetRepository(_context);

        public BudgetExpenseRepository BudgetExpenseRepository => new BudgetExpenseRepository(_context);

        public ExpenseRevenueCategoryRepository CategoryRespository => new ExpenseRevenueCategoryRepository(_context);

        public ReconciliationRepository ReconciliationRepository => new ReconciliationRepository(_context);

        public TransactionRepository TransactionRepository => new TransactionRepository(_context);

        public AccountRepository AccountRepository => new AccountRepository(_context);

        public AccountBalanceRepository AccountBalanceRepository => new AccountBalanceRepository(_context);

        public bool SaveChanges()
        {
            bool hasNoChanges = !_context.ChangeTracker.HasChanges();
            try
            {
                return _context.SaveChanges() > 0 || hasNoChanges;
            }
            catch (Exception ex)
            {
                _context.ChangeTracker.Clear();
                    throw new UnableToSaveDataException(ex.Message);
                
            }
        }
    }
}

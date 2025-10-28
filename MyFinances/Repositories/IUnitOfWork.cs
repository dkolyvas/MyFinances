using MyFinances.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public interface IUnitOfWork
    {
        public AccountRepository AccountRepository { get; }
        public AccountBalanceRepository AccountBalanceRepository { get; }
        public BudgetRepository BudgetRepository { get; }
        public BudgetExpenseRepository BudgetExpenseRepository { get; }
        public ExpenseRevenueCategoryRepository CategoryRespository {  get; }
        public ReconciliationRepository ReconciliationRepository { get; }
        public TransactionRepository TransactionRepository { get; }

        public bool SaveChanges();
    }
}

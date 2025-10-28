using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Services
{
    public interface IAppServices
    {
        public AccountService AccountService { get; }
        public BudgetService BudgetService { get; }

        public ExpenseRevenueCategoryService ExpenseRevenueCategoryService { get;}
        public ReconciliationService ReconciliationService { get; }

        public TransactionService TransactionService { get; }

    }
}

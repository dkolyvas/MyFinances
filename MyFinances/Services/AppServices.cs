using AutoMapper;
using MyFinances.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Services
{
    public class AppServices : IAppServices
    {
        private IUnitOfWork _repositories;
        private IMapper _mapper;

        public AppServices(IUnitOfWork repositories, IMapper mapper)
        {
            _mapper = mapper;
            _repositories = repositories;
            
        }

        public AccountService AccountService => new AccountService(_repositories, _mapper);
        public BudgetService BudgetService => new BudgetService( _mapper, _repositories);
        public ExpenseRevenueCategoryService ExpenseRevenueCategoryService => new ExpenseRevenueCategoryService(_mapper, _repositories);
        public ReconciliationService ReconciliationService => new ReconciliationService(_mapper, _repositories);
        public TransactionService TransactionService => new TransactionService(_mapper, _repositories);

        
    }
}

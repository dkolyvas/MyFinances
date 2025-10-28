using AutoMapper;
using MyFinances.DTO;
using MyFinances.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using MyFinances.Data;
using MyFinances.Exceptions;

namespace MyFinances.Services
{
    public class BudgetService
    {
        private IMapper _mapper;

        private IUnitOfWork _repositories;

        public BudgetService(IMapper mapper, IUnitOfWork repositories)
        {
            _mapper = mapper;
            _repositories = repositories;
        }

        public BudgetDTO GetBudgetById(int id)
        {
            var dbResult = _repositories.BudgetRepository.FindById(id);
            var result = _mapper.Map<BudgetDTO>(dbResult);
            if (dbResult != null && dbResult.BudgetExpenses != null)
            {
                List<BudgetExpenseDTO> expenseList = _mapper.Map<List<BudgetExpenseDTO>>(dbResult.BudgetExpenses);
                var transactionTotal = _repositories.TransactionRepository.GetTransactionAggregations(dbResult.StartDate, dbResult.EndDate);
                foreach (var expense in expenseList)
                { 
                    var aggregation = transactionTotal.Where(a => a.CategoryId == expense.ExpenseCategoryId).FirstOrDefault();
                    if(aggregation != null && aggregation?.Sum != null) expense.ActualValue = aggregation.Sum;
                }
                result.Expenses = new ObservableCollection<BudgetExpenseDTO>(expenseList);
                decimal? totalEstimated = expenseList.Select(e => e.EstimatedValue).Sum();
                decimal? totalActual = expenseList.Select(e => e.ActualValue).Sum();
                result.Total = new BudgetExpenseDTO()
                {
                    ExpenseCategoryName = "Σύνολο",
                    EstimatedValue = totalEstimated,
                    ActualValue = totalActual
                };
            }
            return result;
        }

        public List<BudgetDTO> GetAll()
        {
            var result = _mapper.Map<List<BudgetDTO>>(_repositories.BudgetRepository.GetAll());
            return result;
        }

        public void UpdateBudget(BudgetDTO updateData)
        {
            var updatedBudget = _mapper.Map<Budget>(updateData);
            if (updatedBudget == null ||updatedBudget.Id == null) throw new EntityNotFoundException("Budget");
            var updatedExpenses = _mapper.Map<List<BudgetExpense>>(updateData.Expenses.Where(be => be.Id != null).ToList());
            var addedExpenses = _mapper.Map<List<BudgetExpense>>(updateData.Expenses.Where(be => be.Id == null).ToList());
          //  List<int> deletedExpenses = updateData.Expenses.Where(be => be.IsDeleted && be.Id != null).Select(be => (int)be.Id).ToList();

            var dbResult = _repositories.BudgetRepository.UpdateOne(updatedBudget, updatedBudget.Id);
            var results = _repositories.BudgetExpenseRepository.AddRange(addedExpenses);
            foreach(var expense in updatedExpenses)
            {
               var updateResult =  _repositories.BudgetExpenseRepository.UpdateOne(expense, expense.Id);
            }
          //  _repositories.BudgetExpenseRepository.DeleteRange(deletedExpenses);

            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();

        }

        public int AddBudget(BudgetDTO addData)
        {
            var dbNewBudget = _repositories.BudgetRepository.Add(_mapper.Map<Budget>(addData));
            if(!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            List<BudgetExpense> addExpenses = _mapper.Map<List<BudgetExpense>>(addData.Expenses.ToList());
            foreach(var item  in addExpenses)
            {
                item.BudgetId = dbNewBudget.Id;
            }
            var dbBudgetExpenses = _repositories.BudgetExpenseRepository.AddRange(addExpenses);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return dbNewBudget.Id;
        }

        public void DeleteBudget(int id)
        {
            _repositories.BudgetRepository.DeleteBudget(id);
        }

        public BudgetDTO LoadBudgetTemplate(DateOnly StartDate, DateOnly EndDate)
        {
            List<ExpenseRevenueCategory> expenseCategories = _repositories.CategoryRespository.GetExpenseCategories();
            BudgetDTO result = new()
            {
                StartDate = StartDate,
                EndDate = EndDate,
                Expenses = new()
            };
            foreach (var expenseCategory in expenseCategories)
            {
                BudgetExpenseDTO expense = new()
                {
                    ExpenseCategoryId = expenseCategory.Id,
                    ExpenseCategoryName = expenseCategory.Name,
                    EstimatedValue = 0
                };
                result.Expenses.Add(expense);
            }
            return result;
        }
    }
}

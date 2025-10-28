using AutoMapper;
using MyFinances.Data;
using MyFinances.DTO;
using MyFinances.Exceptions;
using MyFinances.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Services
{
    public class TransactionService
    {
        private IMapper _mapper;
        private IUnitOfWork _repositories;

        public TransactionService(IMapper mapper, IUnitOfWork repositories)
        {
            _mapper = mapper;
            _repositories = repositories;
        }

        public ObservableCollection<TransactionDTO> GetTransactions(DateOnly dateFrom, DateOnly dateTo, int? categoryId = null)
        {
            List<Transaction> transactions = new List<Transaction>();
            if(categoryId == null)
            {
                transactions = _repositories.TransactionRepository.FindPeriodTransactions(dateFrom, dateTo);
            }
            else
            {
                transactions = _repositories.TransactionRepository.FindPeriodTransactions(dateFrom, dateTo, (int)categoryId);
            }
            return new ObservableCollection<TransactionDTO>(_mapper.Map<List<TransactionDTO>>(transactions));

        }

        public TransactionDTO AddTransaction(TransactionDTO addData)
        {
            Transaction newTransaction = _repositories.TransactionRepository.Add(_mapper.Map<Transaction>(addData));
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            addData.Id = newTransaction.Id;
            return addData;
        }

        public ObservableCollection<TransactionDTO> AddTransactions(ObservableCollection<TransactionDTO> transactions)
        {
            List<Transaction> inputData = _mapper.Map<List<Transaction>>(transactions.ToList());
            var result = _repositories.TransactionRepository.AddRange(inputData);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return new ObservableCollection<TransactionDTO>(_mapper.Map<List<TransactionDTO>>( result));
        }

        public void UpdateTransaction(TransactionDTO updateData)
        {
            if (updateData.Id == null) throw new EntityNotFoundException("Transaction");
            Transaction updatedTransaction = _repositories.TransactionRepository.UpdateOne(_mapper.Map<Transaction>(updateData), (long)updateData.Id);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException(); 
        }

        public void DeleteTransaction(long id)
        {
            _repositories.TransactionRepository.DeleteOne(id);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
        }

        private decimal CalculateMarketGains(Reconciliation startReconciliation, Reconciliation endReconciliation)
        {
            decimal resultSum = 0;
            foreach(AccountBalance endBalance in endReconciliation.AccountBalances)
            {
                AccountBalance? startBalance = startReconciliation.AccountBalances.Where(ab => ab.AccountId == endBalance.AccountId).FirstOrDefault();
                if (!(endBalance.Account.IsForeignCurrency || endBalance.Account.HasMarketChange)) continue;
                if (startBalance == null) continue;
               
                decimal startExchangeRate = startBalance.ExchangeRate ?? 1;
                decimal endExchangeRate = endBalance.ExchangeRate ?? 1;
                decimal netDeposit;
                if (endBalance.Account.HasMarketChange) netDeposit = (endBalance.Deposits ?? 0 - endBalance.Withdrawals ?? 0);
                else netDeposit = endBalance.Balance - startBalance.Balance;
                decimal marketChange = (endBalance.Balance - netDeposit) * endExchangeRate - startBalance.Balance * startExchangeRate;
                resultSum += marketChange;
            }
            return resultSum;
        }

        private AggregateSum CalculateUntrackedDifferences(Reconciliation startReconicliation, Reconciliation endReconciliation, 
            decimal marketGains)
        {
            decimal startTotalAccountBalance = 0;
            decimal endTotalAccountBalance = 0;
            decimal totalTransactions = 0;
{
            //foreach(AccountBalance startABalance in startReconicliation.AccountBalances)
            //{
            //        startTotalAccountBalance += startABalance.Balance * (startABalance.ExchangeRate ?? 1);
            //}
            //foreach(AccountBalance endABalance in endReconciliation.AccountBalances)
            //{
            //        endTotalAccountBalance += endABalance.Balance * (endABalance.ExchangeRate ?? 1);
            }
            startTotalAccountBalance = startReconicliation.AccountBalances.Sum(ab => ab.Balance * (ab.ExchangeRate ?? 1));
            endTotalAccountBalance = endReconciliation.AccountBalances.Sum( ab => ab.Balance * ( ab.ExchangeRate ?? 1));
            totalTransactions = _repositories.TransactionRepository.GetTransactionSumForPeriod(startReconicliation.Date, endReconciliation.Date)
                + marketGains;

            return new AggregateSum
            {
                CategoryId = -2,
                CategoryName = "Μη καταγεγραμμένες διαφορές",
                IsExpense = true,
                // The first term is the net expenditure according to account balance change
                //The second term is the total negative (since expenditure has a factor of -1) expenditure according
                // to the recorded transactions. The result is the difference between account balance reduction and recorded total
                //expenditures which gives untracked differences. If all transactions are recorded the result must be 0
                Sum = (startTotalAccountBalance - endTotalAccountBalance) + totalTransactions 
            };

        }

        public List<AggregateSum> GetAggregateTransactions(DateOnly startDate, DateOnly endDate)
        {
            List<Reconciliation> reconciliations = _repositories.ReconciliationRepository.FindPeriodReconciliations(startDate, endDate);
            List<AggregateSum> aggregations = _repositories.TransactionRepository.GetTransactionAggregations(startDate, endDate);
            decimal marketGains = 0;
            if(reconciliations.Count > 1)
            {
                Reconciliation currentReconciliation = reconciliations[0];
                Reconciliation? previousReconciliation;
                for(int i = 1; i <  reconciliations.Count; i++)
                {
                    previousReconciliation = currentReconciliation;
                    currentReconciliation = reconciliations[i];
                    marketGains += CalculateMarketGains(previousReconciliation, currentReconciliation);
                }
                AggregateSum marketGainAggrecation = new AggregateSum
                {
                    CategoryId = -1,
                    CategoryName = "Υπεραξίες Αγοράς",
                    IsExpense = false,
                    Sum = marketGains
                };
                aggregations.Add(marketGainAggrecation);
           
                var untrackedDifferences = CalculateUntrackedDifferences(reconciliations.First(), reconciliations.Last(),marketGains);
                aggregations.Add(untrackedDifferences);
            }
            return aggregations;

        }
        
    }
}

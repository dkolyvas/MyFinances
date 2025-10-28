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
    public class ReconciliationService
    {
        private IMapper _mapper;
        private IUnitOfWork _repositories;

        public ReconciliationService(IMapper mapper, IUnitOfWork repositories)
        {
            _mapper = mapper;
            _repositories = repositories;
        }

        public ReconciliationDTO GetReconciliationById(int id)
        {
            var reconciliation = _repositories.ReconciliationRepository.FindById(id);
            var result = _mapper.Map<ReconciliationDTO>(reconciliation);
            var aBalances = _mapper.Map<List<AccountBalanceDTO>>(reconciliation.AccountBalances);
            result.Balances = new ObservableCollection<AccountBalanceDTO>(aBalances);
            return result;
        }

        public ObservableCollection<ReconciliationDTO> GetAll()
        {
            var dbResult = _repositories.ReconciliationRepository.GetAll();
            return new ObservableCollection<ReconciliationDTO>(_mapper.Map<List<ReconciliationDTO>>(dbResult));
        }

        public void UpdateReconcilation(ReconciliationDTO updateData)
        {
            /* var addList = updateData.Balances.Where(ab => ab.Added == true).ToList();
             List<int> deleteList = updateData.Balances.Where(ab => ab.Deleted && ab.Id !=null).Select(ab => (int)ab.Id).ToList();
             var updateList = updateData.Balances.Where(ab => ab.Updated && ab.Id != null).ToList();
             var newData = _mapper.Map<Reconciliation>(updateData);

            var result = _repositories.ReconciliationRepository.UpdateOne(newData, newData.Id);
             _repositories.AccountBalanceRepository.DeleteRange(deleteList);
             foreach(var item in updateList)
             {
                 var abResult = _repositories.AccountBalanceRepository.UpdateOne(_mapper.Map<AccountBalance>(item), (long)item.Id);
             }
             var abResults = _repositories.AccountBalanceRepository.AddRange(_mapper.Map<List<AccountBalance>>(addList));

             var dbResult = _repositories.SaveChanges();*/
            var newData = _mapper.Map<Reconciliation>(updateData);
            var dbResult = _repositories.ReconciliationRepository.UpdateOne(newData, newData.Id);
            var previousBalances = _repositories.AccountBalanceRepository.FindReconciliationAccountBalances((int)updateData.Id);
            var deleteList = previousBalances.Where(previousAB => !updateData.Balances.Any(updateAB => updateAB.Id == previousAB.Id)).Select(a => a.Id).ToList();
            if(deleteList is not null) _repositories.AccountBalanceRepository.DeleteRange(deleteList);
            List<AccountBalance> updatedBalances = new();
            foreach (var item in updateData.Balances)
            {
                AccountBalance abResult;
                if (item.Id != null)
                {
                    abResult = _repositories.AccountBalanceRepository.UpdateOne(_mapper.Map<AccountBalance>(item), (int)item.Id);
                    updatedBalances.Add(abResult);
                }
                else
                {
                  //  item.ReconciliationId = (int)updateData.Id;
                    abResult = _repositories.AccountBalanceRepository.Add(_mapper.Map<AccountBalance>(item));
                    updatedBalances.Add(abResult);
                }
            }
           // var result = _mapper.Map<ReconciliationDTO>(dbResult);
        //    result.Balances =new ObservableCollection<AccountBalanceDTO>( _mapper.Map<List<AccountBalanceDTO>>(updatedBalances));
            
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();

           // return result;

            
            
        }

        public ReconciliationDTO LoadTemplateReconciliation(DateOnly date)
        {
            var accounts = _repositories.AccountRepository.FindActiveAccountsForDate(date);
            ReconciliationDTO result = new()
            {
                Date = date,
            };
            foreach (var account in accounts)
            {
                result.Balances.Add(
                    new AccountBalanceDTO()
                    {
                        AccountId = account.Id,
                        AccountName = account.Name,
                        Balance = 0,
                        IsForeignCurrency = account.IsForeignCurrency,
                        HasMarketChange = account.IsForeignCurrency || account.HasMarketChange
                    });
            }
            return result;
        }

        public ReconciliationDTO StartUpdateBalances(ReconciliationDTO reconciliation)
        {
            if (reconciliation.Date is null) throw new Exception("Πρέπει να ορίσετε μια ημερομηνία");
            var accounts = _repositories.AccountRepository.FindActiveAccountsForDate((DateOnly)reconciliation.Date);
 
            
            var remainingBalances = reconciliation.Balances.Where(b => accounts.Any(a => a.Id == b.AccountId)).ToList();
            reconciliation.Balances = new ObservableCollection<AccountBalanceDTO>(_mapper.Map<List<AccountBalanceDTO>>(remainingBalances));
            
            
            foreach(var account in accounts)
            {
                if(!reconciliation.Balances.Any(b => b.AccountId == account.Id))
                {
                    reconciliation.Balances.Add(
                        new AccountBalanceDTO()
                        {
                            AccountId = account.Id,
                            AccountName = account.Name,
                            Balance = 0,
                            IsForeignCurrency = account.IsForeignCurrency,
                            HasMarketChange = account.IsForeignCurrency || account.HasMarketChange,
                            ReconciliationId = reconciliation.Id
                        });
                }
            }
           return reconciliation;
        }

        public int AddReconciliation(ReconciliationDTO addData)
        {
            if (addData.Balances.Count == 0) throw new Exception("No data to be stored");

            var resultRec = _repositories.ReconciliationRepository.Add(_mapper.Map<Reconciliation>(addData));
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();

            List<AccountBalance> newBalances = _mapper.Map<List<AccountBalance>>(addData.Balances.ToList());
            
            foreach(var item in newBalances)
            {
                item.ReconciliationId = resultRec.Id;
            }
            var resultAbs = _repositories.AccountBalanceRepository.AddRange(newBalances);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return resultRec.Id;
           // resultRec.AccountBalances = resultAbs;
           // return _mapper.Map<ReconciliationDTO>(resultRec);
        }

        public void DeleteReconciliation(int reconciliationId)
        {
            _repositories.AccountBalanceRepository.DeleteRangeForReconciliation(reconciliationId);
            _repositories.ReconciliationRepository.DeleteOne(reconciliationId);
            
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
        }
    }
}

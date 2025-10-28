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
    public class AccountService
    {
        private IUnitOfWork _repositories;

        private IMapper _mapper;

        public AccountService(IUnitOfWork repositories, IMapper mapper)
        {
            _repositories = repositories;
            _mapper = mapper;
        }

        public ObservableCollection<AccountDTO> GetAccounts(DateOnly? date = null )
        {
            List<Account> dbData;
            if(date != null)
            {
                dbData = _repositories.AccountRepository.FindActiveAccountsForDate((DateOnly)date);
            }
            else
            {
                dbData = _repositories.AccountRepository.GetAll();
            }

                return new ObservableCollection<AccountDTO>(_mapper.Map<List<AccountDTO>>(dbData));
        }

        public List<AccountDTO> GetAllAccounts()
        {
            var dbData = _repositories.AccountRepository.GetAll();
            return _mapper.Map < List<AccountDTO>>(dbData);
        }

        public AccountDTO GetAccount(int id)
        {
            return _mapper.Map<AccountDTO>(_repositories.AccountRepository.FindById(id));
        }

        public AccountDTO AddAccount(AccountDTO account)
        {
            if(account.OpeningDay == null) account.OpeningDay = DateOnly.FromDateTime(DateTime.Now);
            var result = _repositories.AccountRepository.Add(_mapper.Map<Account>(account));
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return _mapper.Map<AccountDTO>(result);
        }

        public AccountDTO UpdateAccount(AccountDTO updateData)
        {
            if(updateData.Id == null) throw new EntityNotFoundException("Account");
            var result = _repositories.AccountRepository.UpdateOne(_mapper.Map<Account>(updateData),(int)updateData.Id);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return _mapper.Map<AccountDTO>(result);

        }

      /*  public void UpdateAccountList(ObservableCollection<AccountDTO> accountList, List<int> deleteList)
        {
            List<Account> addList = _mapper.Map<List<Account>>(accountList.Where(a => a.Id == null).ToList());
            List<Account> updateList = _mapper.Map<List<Account>>(accountList.Where( a => a.IsUpdated && a.Id != null).ToList());
            
            foreach(int id in deleteList)
            {
                _repositories.AccountRepository.DeleteAccount(id);
            }
            foreach(Account account in updateList)
            {
                _repositories.AccountRepository.UpdateOne(account, account.Id);
            }
            var addresult = _repositories.AccountRepository.AddRange(addList);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
        }*/

        public void DeleteAccount(int id)
        {
            
            _repositories.AccountBalanceRepository.DeleteRangeForAccount(id);
            _repositories.AccountRepository.DeleteAccount(id);
            if(!_repositories.SaveChanges()) throw new UnableToSaveDataException();
        }
    }
}

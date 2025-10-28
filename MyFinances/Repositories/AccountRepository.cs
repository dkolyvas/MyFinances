using Microsoft.EntityFrameworkCore;
using MyFinances.Data;
using MyFinances.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class AccountRepository : BaseRepository<Account>
    {
        public AccountRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public List<Account> FindActiveAccountsForDate(DateOnly date)
        {
            return _dbContext.Accounts.Where(a => a.OpeningDay <= date && (a.ClosingDay == null || a.ClosingDay >= date)).ToList();
        }

        public void DeleteAccount(int id)
        {
            Account? account = _dbContext.Accounts.Where(a => a.Id == id).FirstOrDefault();
            if (account == null) throw new EntityNotFoundException("Account");
            if (_dbContext.AccountBalances.Where(ab =>ab.AccountId == id).Count() > 0) throw new DeleteFailureException("The requested account couldn't be deleted as" +
                "there are Account Balance records that associated with it");
            _dbContext.Accounts.Remove(account);
        }
    }
}

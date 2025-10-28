using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MyFinances.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Repositories
{
    public class AccountBalanceRepository : BaseRepository<AccountBalance>
    {
        public AccountBalanceRepository(MyfinancesContext dbContext) : base(dbContext)
        {

        }

        public List<AccountBalance> FindReconciliationAccountBalances(int reconciliationId)
        {
            return _dbContext.AccountBalances.Include(ab => ab.Account).Where(ab => ab.ReconciliationId == reconciliationId).ToList();
        }

        public void DeleteRangeForAccount(int accountId)
        {
            var items = _dbContext.AccountBalances.Where(ab => ab.AccountId == accountId).ToList();  
            _dbContext.RemoveRange(items);
        }

        public void DeleteRangeForReconciliation(int reconciliationId)
        {
            List<AccountBalance> items = _dbContext.AccountBalances.Where(ab => ab.ReconciliationId == reconciliationId).ToList();
            _dbContext.RemoveRange(items);
        }

        public void DeleteRange(List<int> ids)
        {
            List<AccountBalance> items = _dbContext.AccountBalances.Where(ab => ids.Contains(ab.Id)).ToList();
            _dbContext.RemoveRange(items);
            
        }
    }
}

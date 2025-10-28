using Microsoft.EntityFrameworkCore;
using MyFinances.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyFinances.Repositories
{
    public class ReconciliationRepository : BaseRepository<Reconciliation>
    {
        public ReconciliationRepository(MyfinancesContext dbContext) : base(dbContext)
        {
        }

        public  Reconciliation? FindById(int id)
        {
            return _dbContext.Reconciliations.Include(r => r.AccountBalances).ThenInclude(ab => ab.Account).Where(r => r.Id == id).FirstOrDefault();
        }

        public List<Reconciliation> FindPeriodReconciliations(DateOnly startDate, DateOnly endDate)
        {
            return _dbContext.Reconciliations.Include(r => r.AccountBalances).ThenInclude(ab => ab.Account)
                .Where(r => r.Date >= startDate && r.Date <= endDate).OrderBy(r => r.Date).ToList();
        }

        public override List<Reconciliation> GetAll()
        {
            return _dbContext.Reconciliations.OrderBy(r=> r.Date).ToList();
        }

        public void DeleteOne(int id)
        {
            var item = _dbContext.Reconciliations.Find(id);
            _dbContext.Reconciliations.Remove(item);
        }
    }
}

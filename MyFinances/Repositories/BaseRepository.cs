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
    public class BaseRepository<T> where T : class
    {
        protected MyfinancesContext _dbContext;
        protected DbSet<T> _table;

        public BaseRepository(MyfinancesContext dbContext)
        {
            _dbContext = dbContext;
            _table = _dbContext.Set<T>();
        }

        public virtual T? FindById(long id)
        {
            T result = _table.Find(id);
            if (result is null) throw new EntityNotFoundException(typeof(T).Name);
            return result;
        }

        public virtual List<T> GetAll()
        {
            return _table.ToList();
        }

        public T? Add(T item) 
        { 
            _table.Add(item);
            return item;
        }

        public List<T> AddRange(List<T> items)
        {
            _table.AddRange(items);
            return items;
        }

        public T? UpdateOne(T updatedItem, long id)
        {
            T? dbValue = _table.Find(id);
            if (dbValue is null) throw new EntityNotFoundException(typeof (T).Name);
            if (dbValue != null) 
            { 
                _dbContext.Entry(dbValue).CurrentValues.SetValues(updatedItem);
                _dbContext.Entry(dbValue).State = EntityState.Modified;
            }
            return dbValue;
        }
        public T? UpdateOne(T updatedItem, int id)
        {
            T? dbValue = _table.Find(id);
            if (dbValue is null) throw new EntityNotFoundException(typeof(T).Name);
            if (dbValue != null)
            {
                _dbContext.Entry(dbValue).CurrentValues.SetValues(updatedItem);
                _dbContext.Entry(dbValue).State = EntityState.Modified;
            }
            return dbValue;
        }

        public virtual void DeleteOne(long id)
        {
            T? item = _table.Find(id);
            if (item is null) throw new EntityNotFoundException(typeof(T).Name);
            _table.Remove(item);
        }



       

       

    }
}

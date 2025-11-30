using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TabaccoShopCatalog.DAL.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(long id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(long id);
        Task<int> SaveChangesAsync();
        IQueryable<T> Query();

    }
}

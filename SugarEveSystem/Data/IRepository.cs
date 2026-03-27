using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarEveSystem.Data
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        // Special GetById for string keys (like BaseSerial.Unicodigo)
        Task<T?> GetByIdAsync(string id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        // Special Delete for string keys
        Task DeleteAsync(string id);
        Task SaveChangesAsync();
    }
}

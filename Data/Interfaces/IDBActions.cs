using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface IDBActions : IDisposable
    {
        List<T> GetAll<T>(string sqlCommand, object parameters = default)
            where T : class;

        List<T> GetAll<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class;

        Task<List<T>> GetAllAsync<T>(string sqlCommand, object parameters = default)
            where T : class;

        Task<List<T>> GetAllAsync<T, TFilters>(string sqlCommand, object parameters = default)
            where T : class
            where TFilters : class;

        T Find<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class;

        Task<T> FindAsync<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class;

        T Find<T>(string sqlCommand, object parameters = default)
            where T : class;

        Task<T> FindAsync<T>(string sqlCommand, object parameters = default)
            where T : class;

        Task<int> SaveChangesAsync(string sqlCommand, object parameters=null);
    }
}

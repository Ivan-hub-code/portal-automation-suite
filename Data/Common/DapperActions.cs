using Data.Interfaces;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Common
{
    public class DapperActions : IDBActions
    {

        private readonly IDbConnection _dbConnection;

        #region Constructors
        public DapperActions(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public DapperActions(IDatabaseConnection databaseConnection)
        {
            _dbConnection = databaseConnection.GetDbConnection();
        }
        #endregion

        public List<T> GetAll<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class
        {
            _dbConnection.Open();
            IEnumerable<T> enumeration = _dbConnection.Query<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration?.ToList();
        }

        public async Task<List<T>> GetAllAsync<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class
        {
            _dbConnection.Open();
            IEnumerable<T> enumeration = await _dbConnection.QueryAsync<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration?.ToList();
        }

        public T Find<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class
        {
            _dbConnection.Open();
            T enumeration = _dbConnection.QueryFirstOrDefault<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration;
        }

        public async Task<T> FindAsync<T, TFilters>(string sqlCommand, TFilters parameters = default)
            where T : class
            where TFilters : class
        {
            _dbConnection.Open();
            T enumeration = await _dbConnection.QueryFirstOrDefaultAsync<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration;
        }

        public List<T> GetAll<T>(string sqlCommand, object parameters = null) where T : class
        {
            _dbConnection.Open();
            IEnumerable<T> enumeration = _dbConnection.Query<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration?.ToList();
        }

        public async Task<List<T>> GetAllAsync<T>(string sqlCommand, object parameters = null) where T : class
        {
            _dbConnection.Open();
            IEnumerable<T> enumeration = await _dbConnection.QueryAsync<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration?.ToList();
        }

        public T Find<T>(string sqlCommand, object parameters = null) where T : class
        {
            _dbConnection.Open();
            T enumeration = _dbConnection.QueryFirstOrDefault<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration;
        }

        public async Task<T> FindAsync<T>(string sqlCommand, object parameters = null) where T : class
        {
            _dbConnection.Open();
            T enumeration = await _dbConnection.QueryFirstOrDefaultAsync<T>(sqlCommand, parameters);
            _dbConnection.Close();
            return enumeration;
        }

        public async Task<int> SaveChangesAsync(string sqlCommand, object parameters) => await _dbConnection.ExecuteAsync(sqlCommand, parameters);

        public void Dispose()
        {
            _dbConnection.Dispose();

            GC.SuppressFinalize(this);
        }

        public Task<List<T>> GetAllAsync<T, TFilters>(string sqlCommand, object parameters = null)
            where T : class
            where TFilters : class
        {
            throw new NotImplementedException();
        }
    }
}

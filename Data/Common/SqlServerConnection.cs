using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Common
{
    public class SqlServerConnection : IDatabaseConnection
    {
        #region Fields
        private readonly string _connectionString;
        private readonly IDbConnection _dbConnection;
        #endregion

        #region Constructors
        public SqlServerConnection(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("Debes especificar una cadena de conexión válida", nameof(connectionString));
            }

            _connectionString = connectionString;
            _dbConnection = new SqlConnection(_connectionString);
        }
        #endregion

        public IDbConnection GetDbConnection() => _dbConnection;

        public void Dispose()
        {
            if (_dbConnection.State == ConnectionState.Open)
            {
                _dbConnection.Close();
            }

            _dbConnection.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}

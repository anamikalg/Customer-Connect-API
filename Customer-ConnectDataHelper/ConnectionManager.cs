using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.OracleClient;
//using Oracle.ManagedDataAccess.Client;

namespace LG_CustomerDataHelper
{
    /// <summary>
    /// Team (ValueFirst)
    /// ConnectionManager takes care of establishing the connection to the database parameters specified into web.config or app.config file.
    /// </summary>
    public class ConnectionManager
    {
        private readonly string _connectionString;
        private readonly string _providerName;
        private readonly AssemblyProvider _assemblyProvider;

        public ConnectionManager()
        {
            _connectionString = Configuration.ConnectionString;
            _providerName = Configuration.ProviderName;
            _assemblyProvider = new AssemblyProvider(_providerName);
        }

        public ConnectionManager(string connectionName)
        {
            _connectionString = Configuration.GetConnectionString(connectionName);
            _providerName = Configuration.GetProviderName(connectionName);
            _assemblyProvider = new AssemblyProvider(_providerName);
        }

        public ConnectionManager(string connectionString, string providerName)
        {
            _connectionString = connectionString;
            _providerName = providerName;
            _assemblyProvider = new AssemblyProvider(_providerName);
        }

        public string ConnectionString => _connectionString;
        public string ProviderName => _providerName;

        public IDbConnection GetConnection()
        {
            var connection = _assemblyProvider.Factory.CreateConnection();
            if (connection == null)
                throw new InvalidOperationException($"Unable to create connection using provider '{_providerName}'.");

            connection.ConnectionString = _connectionString;
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to open Oracle connection: {ex.Message}", ex);
            }

            return connection;
        }
    }
}

using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
//using System.Data.OracleClient;
//using Oracle.ManagedDataAccess;
using System.Data;
using System.Threading.Tasks;
//using System.Data.OracleClient;
//using Oracle.ManagedDataAccess.Client;
//using Oracle.ManagedDataAccess.Types;

namespace LG_CustomerDataHelper
{
    public class ODbHelper
    {

        #region "Private Variables"
        private readonly ConnectionManager _connectionManager;
        #endregion

        #region "Constructor Methods"
       
        private ODbHelper()
        {
            _connectionManager = new ConnectionManager();
        }
      
        private ODbHelper(string connectionName)
        {
            _connectionManager = new ConnectionManager(connectionName);
        }
       
        private ODbHelper(string connectionString, string providerName)
        {
            _connectionManager = new ConnectionManager(connectionString, providerName);
        }

        public static ODbHelper Helper { get; private set; }

        #endregion

        #region "Methods returning instance of singleton class"       
        public static ODbHelper GetInstance() => Helper ?? (Helper = new ODbHelper());

        public static ODbHelper GetInstance(string connectionName) => Helper ?? (Helper = new ODbHelper(connectionName));
       
        public static ODbHelper GetInstance(string connectionString, string providerName) => Helper ?? (Helper = new ODbHelper(connectionString, providerName));

        #endregion

        private void AddStandardOutputParams(OracleCommand cmd)
        {
            cmd.Parameters.Add("ERRORCODE", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("ERRORMESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
        }

        private void AddRefCursorParam(OracleCommand cmd, string name = "DATA_CURSOR")
        {
            cmd.Parameters.Add(name, OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        }

        private DataSet ExecuteProcedure(string commandText, OracleParameter[] parameters, bool addRefCursor = true)
        {
            var ds = new DataSet();

            using (var connection = (OracleConnection)_connectionManager.GetConnection())
            using (var cmd = new OracleCommand(commandText, connection) { CommandType = CommandType.StoredProcedure })
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                if (addRefCursor)
                    AddRefCursorParam(cmd);

                AddStandardOutputParams(cmd);

                cmd.ExecuteNonQuery(); // Execute first so cursors become available

                // Loop through all output RefCursor parameters
                foreach (OracleParameter param in cmd.Parameters)
                {
                    if (param.OracleDbType == OracleDbType.RefCursor &&
                        (param.Direction == ParameterDirection.Output || param.Direction == ParameterDirection.InputOutput))
                    {
                        using (var reader = ((OracleRefCursor)param.Value).GetDataReader())
                        {
                            var table = new DataTable(param.ParameterName.TrimStart(':'));
                            table.Load(reader);
                            ds.Tables.Add(table);
                        }
                    }
                }

                /*
                using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    do
                    {
                        var table = new DataTable();
                        table.Load(reader);
                        ds.Tables.Add(table);
                    } while (!reader.IsClosed && reader.NextResult());
                }*/

                /*
                using (var adapter = new OracleDataAdapter(cmd))
                {
                    adapter.Fill(ds);
                }*/

                // Optionally capture output values in a separate table                
                ds.Tables.Add(Convert.ToString(cmd.Parameters["ERRORCODE"].Value));
                ds.Tables.Add(Convert.ToString(cmd.Parameters["ERRORMESSAGE"].Value));
            }
            return ds;
        }

        public DataSet ExecuteDataSet(string commandText, OracleParameter[] parameterCollection) => ExecuteProcedure(commandText, parameterCollection);
        public DataSet ExecuteDataSetWithParameter(string commandText, OracleParameter[] parameterCollection) => ExecuteProcedure(commandText, parameterCollection, addRefCursor: false);
        public DataSet ExecuteDataSetLG(string commandText, OracleParameter[] parameterCollection) => ExecuteProcedure(commandText, parameterCollection, addRefCursor: false);
        public DataSet ExecuteDataSetWithImage(string commandText, OracleParameter[] parameters, byte[] image)
        {
            var ds = new DataSet();
            using (var connection = (OracleConnection)_connectionManager.GetConnection())
            using (var cmd = new OracleCommand(commandText, connection) { CommandType = CommandType.StoredProcedure })
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                AddRefCursorParam(cmd, "DETAIL_CURSOR");

                if (image != null && image.Length > 0)
                {
                    cmd.Parameters.Add(new OracleParameter("SELFIEIMAGE", OracleDbType.Blob)
                    {
                        Value = image,
                        Direction = ParameterDirection.Input
                    });
                }

                AddStandardOutputParams(cmd);

                using (var adapter = new OracleDataAdapter(cmd))
                {
                    adapter.Fill(ds);
                }

                // Capture output values
                var outTable = new DataTable("OutputParams");
                outTable.Columns.Add("ERRORCODE");
                outTable.Columns.Add("ERRORMESSAGE");
                var row = outTable.NewRow();
                row["ERRORCODE"] = Convert.ToString(cmd.Parameters["ERRORCODE"].Value);
                row["ERRORMESSAGE"] = Convert.ToString(cmd.Parameters["ERRORMESSAGE"].Value);
                outTable.Rows.Add(row);
                ds.Tables.Add(outTable);
            }
            return ds;
        }
    }
}

using System;
using System.Collections;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    /// <summary>
    /// Extension of SqlConnection class to perform SQL DB operations
    /// </summary>
    public static class DataHelperExtensions
    {
        /// <summary>
        /// Open Sql DB connection
        /// </summary>
        /// <param name="connectionString">Sql connection string</param>
        /// <returns>Open SqlConnection object</returns>
        public static SqlConnection DBConnect(this SqlConnection sqlConnection, string connectionString)
        {
            try
            {
                sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                return sqlConnection;
            }
            catch (Exception e)
            {
                LogHelpers.Write("ERROR :: " + e.Message);
            }

            return null;
        }

        /// <summary>
        /// Close Sql DB connection
        /// </summary>
        public static void DBClose(this SqlConnection sqlConnection)
        {
            try
            {
                sqlConnection.Close();
            }
            catch (Exception e)
            {
                LogHelpers.Write("ERROR :: " + e.Message);
            }
        }

        /// <summary>
        /// Execute Sql query, store result and close DB connection
        /// </summary>
        /// <param name="queryString">Sql query</param>
        /// <returns>DataTable object with query results, null in case of exception</returns>
        public static DataTable ExecuteQuery(this SqlConnection sqlConnection, string queryString)
        {

            DataSet dataset;
            try
            {
                //Checking the state of the connection
                if (sqlConnection == null || ((sqlConnection != null && (sqlConnection.State == ConnectionState.Closed ||
                    sqlConnection.State == ConnectionState.Broken))))
                    sqlConnection.Open();

                SqlDataAdapter dataAdaptor = new SqlDataAdapter();
                dataAdaptor.SelectCommand = new SqlCommand(queryString, sqlConnection);
                dataAdaptor.SelectCommand.CommandType = CommandType.Text;

                dataset = new DataSet();
                dataAdaptor.Fill(dataset, "table");
                sqlConnection.Close();
                return dataset.Tables["table"];
            }
            catch (Exception e)
            {
                dataset = null;
                sqlConnection.Close();
                LogHelpers.Write("ERROR :: " + e.Message);
                return null;
            }
            finally
            {
                sqlConnection.Close();
                dataset = null;
            }


        }

        /// <summary>
        /// Open Sql DB connection, Execute Scalar and close connection
        /// </summary>
        /// <typeparam name="T">Generic type</typeparam>
        /// <param name="queryString">Sql query</param>
        /// <returns>First column of the first row in the result set returned by query</returns>
        public static T ExecuteSqlTextScalar<T>(this SqlConnection Conn, string queryString)
        {
            try
            {
                Conn.Open();
                SqlCommand cmd = new SqlCommand(queryString, Conn);
                return (T)cmd.ExecuteScalar();
            }
            catch (SqlException )
            {
                throw;
            }
            catch (Exception )
            {
                throw;
            }
            finally
            {
                Conn.Close();
            }
        }

        /// <summary>
        /// Open Sql DB connection, Execute Sql Reader and close connection
        /// </summary>
        /// <typeparam name="T">Generic type</typeparam>
        /// <param name="queryString">Sql query</param>
        /// <returns>SqlDataReader object</returns>
        public static SqlDataReader ExecuteSqlReader<T>(this SqlConnection Conn, string queryString)
        {
            try
            {
                Conn.Open();
                SqlCommand cmd = new SqlCommand(queryString, Conn);
                return cmd.ExecuteReader();
            }
            catch (SqlException )
            {
                throw;
            }
            catch (Exception )
            {
                throw;
            }
            finally
            {
                Conn.Close();
            }
        }

        /// <summary>
        /// Execute Sql stored procedure with parameters
        /// </summary>
        /// <param name="procname">Stored procedure</param>
        /// <param name="parameters">Sql parameters</param>
        /// <returns>DataTable object with results, null in case of exception</returns>
        public static DataTable ExecuteProcWithParamsDT(this SqlConnection Conn, string procname, Hashtable parameters)
        {
            DataSet dataSet;
            try
            {
                SqlDataAdapter dataAdaptor = new SqlDataAdapter();
                dataAdaptor.SelectCommand = new SqlCommand(procname, Conn);
                dataAdaptor.SelectCommand.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    foreach (DictionaryEntry de in parameters)
                    {
                        SqlParameter sp = new SqlParameter(de.Key.ToString(), de.Value.ToString());
                        dataAdaptor.SelectCommand.Parameters.Add(sp);
                    }

                dataSet = new DataSet();
                dataAdaptor.Fill(dataSet, "table");
                Conn.Close();
                return dataSet.Tables["table"];
            }
            catch (Exception e)
            {
                dataSet = null;
                Conn.Close();
                Console.WriteLine("ERROR :: " + e.Message);
                return null;
            }
            finally
            {
                Conn.Close();
                dataSet = null;
            }
        }

    }
}

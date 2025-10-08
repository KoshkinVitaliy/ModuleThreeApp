using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuleThreeApp
{
    public class Database
    {
        private SqlConnection connection = new SqlConnection(
            "Data Source=510ECMAIN\\SQLEXPRESS;Initial Catalog=UsersDB;Integrated Security=True"
            );

        public void OpenConnection()
        {
            if(connection.State == System.Data.ConnectionState.Closed)
            {
                connection.Open();
            }
        }

        public void CloseConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }

        public SqlConnection GetConnection()
        {
            return connection;
        }
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sistema
{
    public class MY_DB
    {
        //Database connection
        private MySqlConnection conn = new MySqlConnection("server=localhost;port=3306;database=ais;username=root;password=;charset=utf8mb4;");

        // create a function to get the connection
        public MySqlConnection getConnection
        {
            get
            {
                return conn;
            }
        }
        // create a funtion to open the connection
        public void openConnection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }

        // create a funtion to close the connection
        public void closeConnection()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}

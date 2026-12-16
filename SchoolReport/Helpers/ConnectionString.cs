using System.Data;
using System.Data.SQLite;

namespace SchoolReport.Helpers
{
    public class ConnectionString
    {
        private SQLiteConnection _connection = new SQLiteConnection(@"Data Source=..\..\Data\2025S1.db");
        public SQLiteConnection OpenConnection()
        {
            if(_connection.State == ConnectionState.Closed)
                _connection.Open();
            return _connection;
        }

        public SQLiteConnection CloseConnection() 
        { 
            if(_connection.State == ConnectionState.Open) 
                _connection.Close();
            return _connection;
        }
    }
}

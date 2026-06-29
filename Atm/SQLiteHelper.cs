using System;
using System.Data;
using System.Data.SQLite;

namespace ATM_Simulator
{
    public class SQLiteHelper
    {
        private static string connectionString = "Data Source=C:\\Users\\moham\\Azimal\\Side Income\\c#\\Atm\\Atm\\Atm\\atm.db;Journal Mode=WAL";

        public static void ExecuteQuery(SQLiteCommand command)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandTimeout = 300;
                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        command.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        public static SQLiteDataReader ExecuteReader(string query)
        {
            try
            {
                SQLiteConnection connection = new SQLiteConnection(connectionString);
                connection.Open();
                SQLiteCommand command = new SQLiteCommand(query, connection);
                return command.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (SQLiteException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
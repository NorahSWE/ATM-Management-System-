using System.Data.SQLite;

namespace ATM_Simulator
{
    public class DatabaseInitializer
    {
        public static void InitializeDatabase()
        {
            using (SQLiteConnection connection = new SQLiteConnection("Data Source=C:\\Users\\moham\\Azimal\\Side Income\\c#\\Atm\\Atm\\Atm\\atm.db"))
            {
                connection.Open();
                string query = "CREATE TABLE IF NOT EXISTS Accounts (AccountNumber TEXT PRIMARY KEY, PIN TEXT, Balance REAL)";
                SQLiteCommand command = new SQLiteCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}
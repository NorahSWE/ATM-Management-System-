using ATM_Simulator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atm
{
    public partial class Form4 : Form
    {
        string accountNumber;

        public Form4(string accountNumber)
        {
            InitializeComponent();
            this.accountNumber = accountNumber;
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            string query = "SELECT Balance FROM Accounts WHERE AccountNumber = '" + accountNumber + "'";
            SQLiteDataReader reader = SQLiteHelper.ExecuteReader(query);

            if (reader.Read())
            {
                double balance = Convert.ToDouble(reader["Balance"]);
                double amount = Convert.ToDouble(txtAmount.Text);

                if (amount > balance)
                {
                    MessageBox.Show("Insufficient balance");
                }
                else
                {
                    balance -= amount;
                    query = "UPDATE Accounts SET Balance = @Balance WHERE AccountNumber = @AccountNumber";
                    SQLiteCommand command = new SQLiteCommand(query);
                    command.Parameters.AddWithValue("@Balance", balance);
                    command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                    SQLiteHelper.ExecuteQuery(command);
                    MessageBox.Show("Withdrawal successful");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form2 dashboard = new Form2(accountNumber);
            dashboard.Show();
            this.Hide();
        }
    }
}

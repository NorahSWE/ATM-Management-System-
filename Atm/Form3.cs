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
    public partial class Form3 : Form
    {
        string accountNumber;

        public Form3(string accountNumber)
        {
            InitializeComponent();
            this.accountNumber = accountNumber;
            this.Load += Form3_Load;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string query = "SELECT Balance FROM Accounts WHERE AccountNumber = '" + accountNumber + "'";
            SQLiteDataReader reader = SQLiteHelper.ExecuteReader(query);

            if (reader != null && reader.Read())
            {
                lblBalance.Text = "Balance: " + reader["Balance"].ToString();
            }
            else
            {
                lblBalance.Text = "Error: No data found";
            }
            lblBalance.Refresh();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form2 dashboard = new Form2(accountNumber);
            dashboard.Show();
            this.Hide();
        }
    }
}

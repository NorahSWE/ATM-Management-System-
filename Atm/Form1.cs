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
using ATM_Simulator;

namespace Atm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Accounts WHERE AccountNumber = '" + txtAccountNumber.Text + "' AND PIN = '" + txtPIN.Text + "'";
            SQLiteDataReader reader = SQLiteHelper.ExecuteReader(query);

            if (reader.Read())
            {
                // Login successful
                MessageBox.Show("Login successful");
                Form2 dashboard = new Form2(txtAccountNumber.Text);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid account number or PIN");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atm
{
    public partial class Form2 : Form
    {
        string accountNumber;

        public Form2(string accountNumber)
        {
            InitializeComponent();
            this.accountNumber = accountNumber;
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            Form3 balance = new Form3(accountNumber);
            balance.Show();
            this.Hide();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Form4 withdraw = new Form4(accountNumber);
            withdraw.Show();
            this.Hide();
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Form5 deposit = new Form5(accountNumber);
            deposit.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }
    }
}

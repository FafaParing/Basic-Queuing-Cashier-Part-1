using System;
using System.Windows.Forms;

namespace Basic_Queuing_Cashier
{    //comment
    public partial class QueuingForm : Form

    {
        private CashierClass cashier;

        public QueuingForm()
        {
            InitializeComponent();
            cashier = new CashierClass();
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            string newNumber = cashier.CashierGeneratedNumber("P - ");
            lblQueue.Text = newNumber;
            cashier.AddToQueue(newNumber);
        }
    }
}

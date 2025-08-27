using System;
using System.Collections;
using System.Windows.Forms;

namespace Basic_Queuing_Cashier
{
    public partial class CashierWindowQueueForm : Form
    {
        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        // ayaw magcommit pag walang bago
        //elizer
        public CashierWindowQueueForm()
        {
            InitializeComponent();
            listCashierQueue.View = View.List;

            timer.Interval = 1000;
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();
            foreach (object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string servingNow = CashierClass.PeekNext();

            if (servingNow != null)
            {
                CashierClass.DequeueNext(); 
                DisplayCashierQueue(CashierClass.CashierQueue);
            }
            else
            {
                MessageBox.Show("No more students in queue!");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }
    }
}

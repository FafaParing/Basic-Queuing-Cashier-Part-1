using System;
using System.Windows.Forms;

namespace Basic_Queuing_Cashier
{
    public partial class DisplayMonitorForm : Form
    {
        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        public DisplayMonitorForm()
        {
            InitializeComponent();

            timer.Interval = 1000;
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string next = CashierClass.PeekNext();
            if (next != null)
                lblNowServing.Text = next;
            else
                lblNowServing.Text = "----";
        }

        private void lblNowServing_Click(object sender, EventArgs e)
        {

        }
    }
}

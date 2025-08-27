namespace Basic_Queuing_Cashier
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            QueuingForm queuingForm = new QueuingForm();
            CashierWindowQueueForm cashierForm = new CashierWindowQueueForm();
            DisplayMonitorForm displayForm = new DisplayMonitorForm();

            cashierForm.Show();
            displayForm.Show();
            Application.Run(queuingForm);
            Application.Run(new QueuingForm());
            Application.Run(new DisplayMonitorForm());
        }
    }
}
using System;
using System.Collections.Generic;

namespace Basic_Queuing_Cashier
{
    public class CashierClass
    {
        private int x;
        public static string getNumberInQueue = "";
        public static Queue<string> CashierQueue;

        public CashierClass()
        {
            x = 10000;
            if (CashierQueue == null)
                CashierQueue = new Queue<string>();
        }

        public string CashierGeneratedNumber(string prefix)
        {
            x++;
            return prefix + x.ToString();
        }

        public void AddToQueue(string number)
        {
            CashierQueue.Enqueue(number);
            getNumberInQueue = number;
        }

        public static string PeekNext()
        {
            if (CashierQueue.Count > 0)
                return CashierQueue.Peek();
            else
                return null;
        }

        public static string DequeueNext()
        {
            if (CashierQueue.Count > 0)
                return CashierQueue.Dequeue();
            else
                return null;
        }
    }
}

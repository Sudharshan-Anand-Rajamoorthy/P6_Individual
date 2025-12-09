using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6.TradeCenter
{
    /// <summary>
    /// Class to store information about single customer checkout
    /// </summary>
    class CustomerCheckout
    {
        // Auto-properties
        public int No { get; set; } // Number
        public int NumberServed { get; set; } // Number of customers served in checkout
                                              // Constructor with parameters
        public CustomerCheckout(int No = 0, int NumberServed = 0)
        {
            this.No = No;
            this.NumberServed = NumberServed;
        }
        // Overridden method (text representation of a customer checkout)
        public override string ToString()
        {
            return string.Format("{0,8:d} {1,16:d}", No, NumberServed);
        }
    }
}

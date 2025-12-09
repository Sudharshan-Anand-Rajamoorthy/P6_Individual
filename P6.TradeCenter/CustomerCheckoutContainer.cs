using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6.TradeCenter
{
    /// <summary>
    /// Class to store many customer checkouts (1D container)
    /// </summary>
    class CustomerCheckOutContainer
    {
        const int CMax = 100; // maximum number of customer checkouts
        private CustomerCheckout[] CustomerCheckouts; // customer checkout data
                                                      // Auto-property: count customer checkouts
        public int countCustomers { get; private set; } // size
        /// Default constructor (initialization)
        public CustomerCheckOutContainer()
        {
            countCustomers = 0;
            CustomerCheckouts = new CustomerCheckout[CMax]; // memory allocation
        }
        // Indexer
        public CustomerCheckout this[int i]
        {
            get { return CustomerCheckouts[i]; }
            set { CustomerCheckouts[i] = value; }
        }
        // Adds new customer checkout to the end of array
        public void Add(CustomerCheckout customer)
        {
            if (countCustomers < CMax)
                CustomerCheckouts[countCustomers++] = customer;
        }
    }
}

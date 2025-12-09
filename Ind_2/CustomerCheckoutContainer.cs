using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ind_3
{
    internal class CustomerCheckoutContainer
    {
        private const int CMax = 100;

        private CustomerCheckout[] data;

        public int countCustomers { get; private set; }

        public CustomerCheckoutContainer()
        {
            countCustomers = 0;
            data = new CustomerCheckout[CMax];
        }
        public CustomerCheckout this[int i]
        {
            get { return data[i]; }
            set { data[i] = value; }
        }
        public void Add(CustomerCheckout checkout)
        {
            if (countCustomers < CMax)
            {
                data[countCustomers++] = checkout;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ind_3
{
    internal class CustomerCheckout
    {
        public int No { get; set; }
        public int NotWorkingDays { get; set; }

        public CustomerCheckout(int no = 0, int notWorking = 0)
        {
            this.No = no;
            this.NotWorkingDays = notWorking;
        }

        public override string ToString()
        {
            return string.Format("{0,8:d} {1,16:d}", No, NotWorkingDays);
        }
    }
}

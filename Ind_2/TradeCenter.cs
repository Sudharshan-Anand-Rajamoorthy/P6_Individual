using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ind_3
{
    internal class TradeCenter
    {
        private const int CMaxCashiers = 10;
        private const int CMaxDays = 30;

        private int[,] customers;
        public int countCashiers { get; private set; }
        public int countDays { get; private set; }
        public TradeCenter(int countCashiers = 0, int countDays = 0)
        {
            this.countCashiers = countCashiers;
            this.countDays = countDays;
            customers = new int[CMaxCashiers, CMaxDays];
        }
        public int this[int i, int j]
        {
            get
            {
                if (i < CMaxCashiers && j < CMaxDays)
                    return customers[i, j];
                return 0;
            }
            set
            {
                if (i < CMaxCashiers && j < CMaxDays)
                    customers[i, j] = value;
            }
        }
    }
}

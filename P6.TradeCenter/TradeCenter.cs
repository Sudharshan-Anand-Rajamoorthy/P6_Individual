using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6.TradeCenter
{
    /// <summary>
    /// 2D container class (matrix) to store data about served customers by cashiers
    /// </summary>
    class TradeCenter
    {
        const int CMaxCashiers = 10; // max number of rows (cashiers)
        const int CMaxDays = 30; // max number of columns (days)
        private int[,] Customers; // 2D private data array (matrix)
        public int countCashiers { get; private set; } // number of cashers (row count)
        public int countDays { get; private set; } // number of days (column count)
        /// <summary>
        /// Default constructor (value initialization)
        /// </summary>
        public TradeCenter(int countCashiers = 0, int countDays = 0)
        {
            this.countCashiers = countCashiers;
            this.countDays = countDays;
            Customers = new int[CMaxCashiers, CMaxDays];
        }
        // Indexer (2D arrray of integers)
        public int this[int i, int j]
        {
            get
            {
                // Ensure does not exceed boundaries when getting element in 2D array
                if (i < CMaxCashiers && j < CMaxDays)
                    return Customers[i, j];
                return default(int);
            }
            set
            {
                // Ensure does not exceed boundaries when setting element in 2D array
                if (i < CMaxCashiers && j < CMaxDays)
                    Customers[i, j] = value;
            }
        }
    }
}

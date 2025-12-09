using System;

namespace Ind_3
{
    // Container class to store data about family expenses
    internal class Family
    {
        const int CMaxWeeks = 100; // Max number of rows (weeks)
        const int CMaxDays = 7;    // Max number of columns (days)

        private Person[,] Persons; // 2D Data matrix

        // Properties to get the size of the matrix
        public int CountWeeks { get; private set; }
        public int CountDays { get; private set; }

        // Constructor to initialize memory and dimensions
        public Family(int countWeeks = 0, int countDays = 0)
        {
            this.CountWeeks = countWeeks;
            this.CountDays = countDays;
            Persons = new Person[CMaxWeeks, CMaxDays];
        }

        // Indexer to access elements in the 2D array
        public Person this[int i, int j]
        {
            get
            {
                return Persons[i, j];
            }
            set
            {
                Persons[i, j] = value;
            }
        }
    }
}
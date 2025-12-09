namespace Ind_4
{
    // Class to store many expenses (1D container)
    class ExpenseContainer
    {
        const int CMax = 100; // maximum number of expenses
        private Expense[] Expenses; // expense data

        // Auto-property: count of expenses
        public int CountExpenses { get; private set; }

        // Default constructor (initialization)
        public ExpenseContainer()
        {
            CountExpenses = 0;
            Expenses = new Expense[CMax]; // memory allocation
        }

        // Indexer (get, set)
        public Expense this[int i]
        {
            get { return Expenses[i]; }
            set { Expenses[i] = value; }
        }

        // Adds new expense to the end of array
        public void Add(Expense expense)
        {
            if (CountExpenses < CMax)
                Expenses[CountExpenses++] = expense;
        }
    }
}
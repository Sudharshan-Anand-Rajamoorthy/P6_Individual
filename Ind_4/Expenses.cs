namespace Ind_4
{
    // Class to store information about single expense calculation result
    internal class Expense
    {
        // Auto-properties
        public int No { get; set; } // Number (e.g., Week number or Day number)
        public decimal MoneyExpenses { get; set; } // Money expenses (euros)

        // Constructor with parameters
        public Expense(int No = 0, decimal MoneyExpenses = 0m)
        {
            this.No = No;
            this.MoneyExpenses = MoneyExpenses;
        }

        // Overridden method (text representation of Expense)
        public override string ToString()
        {
            return string.Format("{0,7:d} {1,16:c2}", No, MoneyExpenses);
        }
    }
}
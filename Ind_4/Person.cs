using System;

namespace Ind_4
{
    // Class to store data about a single person (family member)
    internal class Person
    {
        // Auto-properties
        public string FamilyMember { get; set; } // Name of the family member
        public decimal DayExpenses { get; set; } // Expense amount

        // Constructor with parameters
        public Person(string familyMember, decimal dayExpenses)
        {
            this.FamilyMember = familyMember;
            this.DayExpenses = dayExpenses;
        }

        // Overridden method to format the output of one person
        public override string ToString()
        {
            return string.Format("{0,8} {1,6:f2} ", FamilyMember, DayExpenses);
        }
    }
}
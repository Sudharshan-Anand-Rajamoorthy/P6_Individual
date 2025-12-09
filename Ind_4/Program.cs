using System;
using System.IO;

namespace Ind_4
{
    internal class Program
    {
        const string CFd = "FamilyExpensesData.txt"; // Input file
        const string CFr = "Results.txt";            // Output file

        static void Main(string[] args)
        {
            // Delete result file if it exists
            if (File.Exists(CFr)) File.Delete(CFr);

            // Create and Read 2D container
            Family familyExpenses = new Family();
            Read(CFd, ref familyExpenses);

            // Print initial data
            Print(CFr, familyExpenses, "Initial data");

            // --- INDIVIDUAL TASK 4 LOGIC STARTS HERE ---

            // Create a 1D container to store the results for each day (Monday-Sunday)
            ExpenseContainer dailyExpenses = new ExpenseContainer();

            // Calculate expenses for each day (1 to 7)
            CalculateDailyExpenses(familyExpenses, dailyExpenses);

            // Print the results to file using the 1D container print method
            PrintExpenses(CFr, "Expenses per Day of Week",
                " --------------------------------\r\n" +
                "     Day No.         Expenses    \r\n" +
                " -------------------------------- ",
                dailyExpenses);

            Console.WriteLine("Program finished working! Check Results.txt");
            Console.ReadKey();
        }

        // INDIVIDUAL TASK 4: Method to calculate expenditures for EACH day
        // It uses the ExpensesForWeekDayX helper method and stores results in ExpenseContainer
        static void CalculateDailyExpenses(Family familyExpenses, ExpenseContainer dailyExpenses)
        {
            // Iterate through every day (columns)
            for (int j = 1; j <= familyExpenses.CountDays; j++)
            {
                // Calculate sum for specific day 'j'
                decimal dailySum = ExpensesForWeekDayX(familyExpenses, j);

                // Create a new Expense object (No = Day number, Money = Sum)
                Expense expense = new Expense(j, dailySum);

                // Add to the 1D container
                dailyExpenses.Add(expense);
            }
        }

        // Helper method: Calculate how many expenses did a family have for indicated day of the week
        // Used by CalculateDailyExpenses
        static decimal ExpensesForWeekDayX(Family familyExpenses, int x)
        {
            decimal sum = 0;
            // Iterate through all weeks (rows) for the specific column 'x'
            for (int i = 0; i < familyExpenses.CountWeeks; i++)
            {
                Person p = familyExpenses[i, x - 1]; // x-1 because array index starts at 0
                sum = sum + p.DayExpenses;
            }
            return sum;
        }

        // Reads initial from file to 2D container of objects
        static void Read(string fd, ref Family familyExpenses)
        {
            using (StreamReader reader = new StreamReader(fd))
            {
                string line = reader.ReadLine();
                int countWeeks = int.Parse(line);

                line = reader.ReadLine();
                int countDays = int.Parse(line);

                // Establish dimensions and allocate memory for 2D array
                familyExpenses = new Family(countWeeks, countDays);

                for (int i = 0; i < countWeeks; i++)
                {
                    line = reader.ReadLine();
                    string[] parts = line.Split(';');

                    for (int j = 0; j < countDays; j++)
                    {
                        string name = parts[2 * j];
                        decimal expenses = decimal.Parse(parts[2 * j + 1]);

                        Person person = new Person(name, expenses);
                        familyExpenses[i, j] = person; // Usage of indexer in 2D array
                    }
                }
            }
        }

        // Prints data of 2D container of objects to a separate file
        static void Print(string fv, Family familyExpenses, string header)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine("Number of weeks {0}", familyExpenses.CountWeeks);
                fr.WriteLine("Number of days {0}", familyExpenses.CountDays);
                fr.WriteLine();

                // Column numbering
                for (int j = 0; j < familyExpenses.CountDays; j++)
                    fr.Write("{0,10}-day ", j + 1);
                fr.WriteLine();

                for (int i = 0; i < familyExpenses.CountWeeks; i++)
                {
                    for (int j = 0; j < familyExpenses.CountDays; j++)
                    {
                        Person person = familyExpenses[i, j];
                        fr.Write("{0}", person.ToString());
                    }
                    fr.WriteLine();
                }
            }
        }

        // Prints contents of expenses (1D Container) to file fv using table format
        static void PrintExpenses(string fv, string note, string header,
                                  ExpenseContainer Expenses)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine();
                fr.WriteLine(note);
                fr.WriteLine(header);
                for (int i = 0; i < Expenses.CountExpenses; i++)
                {
                    Expense expense = Expenses[i];
                    fr.WriteLine(expense.ToString());
                }
                fr.WriteLine("--------------------------------");
            }
        }
    }
}
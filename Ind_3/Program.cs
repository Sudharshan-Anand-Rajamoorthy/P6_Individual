using System;
using System.IO;

namespace Ind_3
{
    internal class Program
    {
        const string CFd = "FamilyExpensesData.txt";  // Input file
        const string CFr = "Results.txt";   // Output file

        static void Main(string[] args)
        {
            // Delete result file if it exists
            if (File.Exists(CFr)) File.Delete(CFr);

            // Create container object
            Family familyExpenses = new Family();

            // Read data
            Read(CFd, ref familyExpenses);

            // Print initial data table
            Print(CFr, familyExpenses, "Initial data");

            // Perform calculations and print results
            using (StreamWriter fr = new StreamWriter(CFr, true))
            {
                fr.WriteLine();
                fr.WriteLine("Results:");
                fr.WriteLine();

                // Standard task: Total expenditures
                fr.WriteLine("Total expenditure: {0,5:c2}.",
                    TotalExpenditures(familyExpenses));

                // Calculate and print expenses for husband
                // first call
                fr.WriteLine("Husband's total expenditure: {0,5:c2}.",
                    ExpensesForMember(familyExpenses, "husband"));

                // Calculate and print expenses for wife
                // second call
                fr.WriteLine("Wife's total expenditure: {0,5:c2}.",
                    ExpensesForMember(familyExpenses, "wife"));
            }

            Console.WriteLine("Program finished working! Check Results.txt");
            Console.ReadKey();
        }

        // Method to read data from file into the container
        static void Read(string fd, ref Family familyExpenses)
        {
            using (StreamReader reader = new StreamReader(fd))
            {
                string line = reader.ReadLine();
                int countWeeks = int.Parse(line);

                line = reader.ReadLine();
                int countDays = int.Parse(line);

                // Initialize the container with dimensions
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
                        familyExpenses[i, j] = person;
                    }
                }
            }
        }

        // Method to print data in table format
        static void Print(string fv, Family familyExpenses, string header)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine("Number of weeks {0}", familyExpenses.CountWeeks);
                fr.WriteLine("Number of days {0}", familyExpenses.CountDays);
                fr.WriteLine();

                // Print column headers
                for (int j = 0; j < familyExpenses.CountDays; j++)
                    fr.Write("{0,10}-day ", j + 1);
                fr.WriteLine();

                // Print matrix rows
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

        // Calculates total money spent by everyone
        static decimal TotalExpenditures(Family familyExpenses)
        {
            decimal sum = 0;
            for (int i = 0; i < familyExpenses.CountWeeks; i++)
            {
                for (int j = 0; j < familyExpenses.CountDays; j++)
                {
                    Person person = familyExpenses[i, j];
                    sum += person.DayExpenses;
                }
            }
            return sum;
        }

        // Calculates expenses for a specific family member
        static decimal ExpensesForMember(Family familyExpenses, string memberName)
        {
            decimal sum = 0;
            for (int i = 0; i < familyExpenses.CountWeeks; i++)
            {
                for (int j = 0; j < familyExpenses.CountDays; j++)
                {
                    Person person = familyExpenses[i, j];
                    // Check if the name matches the requested member (e.g. "husband")
                    if (person.FamilyMember == memberName)
                    {
                        sum += person.DayExpenses;
                    }
                }
            }
            return sum;
        }
    }
}
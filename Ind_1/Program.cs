using P6.TradeCenter;
using System;
using System.IO;

namespace Ind_1
{
    internal class Program
    {
        const string Cfd = "Data.txt";
        const string Cfr = "Results.txt";
        static void Main(string[] args)
        {
            if (File.Exists(Cfr)) File.Delete(Cfr);

            // Create TradeCenter object and read data from file
            TradeCenter tradeCenter = new TradeCenter();
            Read(Cfd, ref tradeCenter);

            // Print the initial table of customers
            Print(Cfr, tradeCenter, "Initial data");

            // Calculate total and individual averages
            int totalCustomers = TotalNumberOfCustomersServed(tradeCenter);

            // Calculate averages per cashier
            double[] averages = new double[tradeCenter.countCashiers];
            for (int i = 0; i < tradeCenter.countCashiers; i++)
            {
                int sum = 0;
                for (int j = 0; j < tradeCenter.countDays; j++)
                    sum += tradeCenter[i, j];

                averages[i] = (double)sum / tradeCenter.countDays;
            }

            // Write results to file
            using (StreamWriter fr = new StreamWriter(Cfr, true))
            {
                fr.WriteLine();
                fr.WriteLine(" Results");
                fr.WriteLine();
                fr.WriteLine("Total number of customers served is: {0}.", totalCustomers);

                fr.WriteLine();
                fr.WriteLine("Average customers per cashier per day:");
                for (int i = 0; i < averages.Length; i++)
                {
                    fr.WriteLine(" Cashier {0}: {1:f2}", i + 1, averages[i]);
                }
            }

            Console.WriteLine("Program finished working! Check Results.txt");
            Console.ReadKey();
        }

        static double[] AveragePerCashier(TradeCenter tradeCenter)
        {
            double[] averages = new double[tradeCenter.countCashiers];

            for (int i = 0; i < tradeCenter.countCashiers; i++)
            {
                int sum = 0;
                for (int j = 0; j < tradeCenter.countDays; j++)
                    sum += tradeCenter[i, j];

                averages[i] = (double)sum / tradeCenter.countDays;
            }

            return averages;
        }

        /// <summary>
        /// Reads initial from file to 2D container
        /// </summary>
        /// <param name="fd">Initial data text filename</param>
        /// <param name="tradeCenter">2D container data</param>
        static void Read(string fd, ref TradeCenter tradeCenter)
        {
            string line;
            using (StreamReader reader = new StreamReader(fd))
            {
                line = reader.ReadLine();
                int countCashiers = int.Parse(line);
                line = reader.ReadLine();
                int countDays = int.Parse(line);
                // Establish dimensions for 2D container
                tradeCenter = new TradeCenter(countCashiers, countDays);
                for (int i = 0; i < countCashiers; i++)
                {
                    line = reader.ReadLine();
                    string[] parts = line.Split(' '); // Whitespace as delimiter
                    for (int j = 0; j < countDays; j++)
                    {
                        int number = int.Parse(parts[j]);
                        tradeCenter[i, j] = number;
                    }
                }
            }
        }
        /// <summary>
        /// Prints data of 2D container to a separate file
        /// </summary>
        /// <param name="fv">Result text file name</param>
        /// <param name="tradeCenter">2D container data</param>
        /// <param name="header">Label (note) above table</param>
        static void Print(string fv, TradeCenter tradeCenter, string header)
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine(header);
                fr.WriteLine();

                fr.WriteLine("Number of cash registers: {0}", tradeCenter.countCashiers);
                fr.WriteLine("Number of days: {0}", tradeCenter.countDays);
                fr.WriteLine();

                fr.WriteLine("Number of served customers (table format)");
                fr.WriteLine();

                fr.Write("      ");
                for (int j = 0; j < tradeCenter.countDays; j++)
                    fr.Write("{0,6}", (j + 1));   
                fr.WriteLine();

                fr.Write("     ");
                for (int j = 0; j < tradeCenter.countDays; j++)
                    fr.Write("-------");
                fr.WriteLine();

                for (int i = 0; i < tradeCenter.countCashiers; i++)
                {
                    fr.Write("{0,4} |", (i + 1)); // satır numarası

                    for (int j = 0; j < tradeCenter.countDays; j++)
                        fr.Write("{0,6}", tradeCenter[i, j]);

                    fr.WriteLine();
                }

                fr.WriteLine();
            }
        }

        /// <summary>
        /// Finds total number of customers served in 2D container
        /// </summary>
        /// <param name="TradeCenter">2D container data</param>
        /// <returns>Sum value of all customers served </returns>
        static int TotalNumberOfCustomersServed(TradeCenter tradeCenter)
        {
            int sum = 0;
            for (int i = 0; i < tradeCenter.countCashiers; i++)
                for (int j = 0; j < tradeCenter.countDays; j++)
                    sum = sum + tradeCenter[i, j];
            return sum;
        }

    }
}

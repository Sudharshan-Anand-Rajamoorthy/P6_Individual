using System;
using System.IO;
using System.Text;

namespace Ind_3
{
    internal class Program
    {
        private const string CFd = "Data.txt";     // Input file
        private const string CFr = "Results.txt";  // Output file

        private static void Main(string[] args)
        {
            TradeCenter tradeCenter = new TradeCenter();

            if (File.Exists(CFr)) { File.Delete(CFr);}

            Read(CFd, ref tradeCenter);
            PrintInitial(CFr, tradeCenter);

            int total = TotalCustomers(tradeCenter);
            PrintTotal(CFr, total);

            //Average checkout per day
            double average = AverageCustomers(tradeCenter);
            PrintAverage(CFr, average);

            //Inactive days per checkout
            CustomerCheckoutContainer inactive = new CustomerCheckoutContainer();
            CountInactiveDays(tradeCenter, inactive);
            PrintInactive(CFr, inactive);

            int minDay;    //Minimum day
            int minValue;
            FindMinDay(tradeCenter, out minDay, out minValue);
            PrintMinDay(CFr, minDay, minValue);

            Console.WriteLine("Program finished working! Check Results.txt");
            Console.ReadKey();
        }

        private static void Read(string fd, ref TradeCenter tradeCenter)
        {
            using (StreamReader reader = new StreamReader(fd, Encoding.UTF8))
            {
                int countCashiers = int.Parse(reader.ReadLine());
                int countDays = int.Parse(reader.ReadLine());

                tradeCenter = new TradeCenter(countCashiers, countDays);

                for (int i = 0; i < countCashiers; i++)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int j = 0; j < countDays; j++)
                    {
                        int number = int.Parse(parts[j]);
                        tradeCenter[i, j] = number;
                    }
                }
            }
        }

        private static void PrintInitial(string fv, TradeCenter t, string header = "Initial data")
        {
            using (StreamWriter fr = new StreamWriter(fv, true, Encoding.UTF8))
            {
                fr.WriteLine(header);
                fr.WriteLine();
                fr.WriteLine("Cash registers: {0}", t.countCashiers);
                fr.WriteLine("Days: {0}", t.countDays);
                fr.WriteLine();
                fr.WriteLine("Number of served customers");

                for (int i = 0; i < t.countCashiers; i++)
                {
                    for (int j = 0; j < t.countDays; j++)
                    {
                        fr.Write("{0,4:d}", t[i, j]);
                    }
                    fr.WriteLine();
                }
            }
        }

        /// <summary>
        /// Calculates total served customers.
        /// </summary>
        private static int TotalCustomers(TradeCenter t)
        {
            int sum = 0;

            for (int i = 0; i < t.countCashiers; i++)
            {
                for (int j = 0; j < t.countDays; j++)
                {
                    sum = sum + t[i, j];
                }
            }

            return sum;

        }

        private static void PrintTotal(string fv, int total)
        {
            using (StreamWriter fr = new StreamWriter(fv, true, Encoding.UTF8))
            {
                fr.WriteLine();
                fr.WriteLine("Results");
                fr.WriteLine();
                fr.WriteLine("Served {0} customers in total", total);
            }
        }
        private static double AverageCustomers(TradeCenter t)
        {
            int sum = 0;

            for (int i = 0; i < t.countCashiers; i++)
            {
                for (int j = 0; j < t.countDays; j++)
                {
                    sum = sum + t[i, j];
                }
            }

            int total = t.countCashiers * t.countDays;

            if (total != 0)
                return (double)sum / total;

            return 0.0;
        }


        private static void PrintAverage(string fv, double average)
        {
            using (StreamWriter fr = new StreamWriter(fv, true, Encoding.UTF8))
            {
                fr.WriteLine("Average customers per checkout per day: {0,8:f2}", average);
            }
        }

        private static void CountInactiveDays(TradeCenter t, CustomerCheckoutContainer results)
        {
            for (int i = 0; i < t.countCashiers; i++)
            {
                int count = 0;

                for (int j = 0; j < t.countDays; j++)
                {
                    if (t[i, j] == 0)
                        count++;
                }

                CustomerCheckout checkout = new CustomerCheckout(i + 1, count);
                results.Add(checkout);
            }
        }


        private static void PrintInactive(string fv, CustomerCheckoutContainer results)
        {
            using (StreamWriter fr = new StreamWriter(fv, true, Encoding.UTF8))
            {
                fr.WriteLine();
                fr.WriteLine("Inactive days in checkouts");
                fr.WriteLine(" --------------------------------");
                fr.WriteLine(" Checkout No.   Not working days ");
                fr.WriteLine(" --------------------------------");

                for (int i = 0; i < results.countCustomers; i++)
                {
                    fr.WriteLine(results[i].ToString());
                }

                fr.WriteLine(" --------------------------------");
            }
        }


        private static void FindMinDay(TradeCenter t, out int dayNo, out int minValue)
        {
            dayNo = -1;
            minValue = int.MaxValue;

            for (int j = 0; j < t.countDays; j++)
            {
                int sum = 0;

                for (int i = 0; i < t.countCashiers; i++)
                {
                    sum = sum + t[i, j];
                }

                if (sum < minValue)
                {
                    minValue = sum;
                    dayNo = j + 1;
                }
            }
        }


        private static void PrintMinDay(string fv, int dayNo, int minValue)
        {
            using (StreamWriter fr = new StreamWriter(fv, true, Encoding.UTF8))
            {
                fr.WriteLine();
                fr.WriteLine("Day with minimum customers is {0} with serving {1} customers.", dayNo, minValue);
            }
        }
    }
}

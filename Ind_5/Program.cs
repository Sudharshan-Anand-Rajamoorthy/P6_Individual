using System;
using System.IO;

namespace Ind_5
{
    internal class Program
    {
        const string CFd = "StudentsTime.txt";
        const string CFr = "Results.txt";

        static void Main(string[] args)
        {
            MultiDimensionalContainer Multi = new MultiDimensionalContainer();
            Read(CFd, ref Multi);

            // Print Initial Data
            using (StreamWriter fr = new StreamWriter(CFr, false))
            {
                fr.WriteLine("Initial data:");
                fr.WriteLine();
                fr.WriteLine("Number of students: {0}", Multi.CountStudents);
                fr.WriteLine("Number of days: {0}", Multi.CountDays);
            }

            Print(CFr, Multi, "Bachelor students (online time = 0)",
                  "Student time spent online");

            using (StreamWriter fr = new StreamWriter(CFr, true))
            {
                fr.WriteLine();
                fr.WriteLine(" Results:");
            }

            // Perform Calculations
            Multi.Update(); // Updates SpentTime in Student objects based on matrix
            Multi.Sort();   // Sorts both containers

            Print(CFr, Multi, "Bachelor students (sorted, online time != 0)",
                  "Student time spent online (sorted)");

            // Additional Tasks
            using (StreamWriter fr = new StreamWriter(CFr, true))
            {
                // Average time task
                int C = 1; // First year students
                fr.WriteLine();
                if (Multi.AverageOnlineTimeForCourse(C) != 0)
                    fr.WriteLine("{0} course students spent {1,6:f2} minutes online on average.",
                        C, Multi.AverageOnlineTimeForCourse(C));
                else
                    fr.WriteLine("no students in course {0}.", C);

                // INDIVIDUAL TASK 5: Count students with 0 time
                int zeroTimeCount = Multi.CountStudentsWithZeroOnlineTime();
                fr.WriteLine();
                fr.WriteLine("Number of bachelor students who did not spend any time online: {0}",
                    zeroTimeCount);
            }

            Console.WriteLine("Program finished working! Check Results.txt");
            Console.ReadKey();
        }

        // Reads initial data from file
        static void Read(string fd, ref MultiDimensionalContainer Multi)
        {
            using (StreamReader reader = new StreamReader(fd))
            {
                int countStudents = int.Parse(reader.ReadLine());
                int countDays = int.Parse(reader.ReadLine());

                // Establish dimensions
                Multi = new MultiDimensionalContainer(countStudents, countDays);

                // Process 1D array of Student objects
                for (int i = 0; i < countStudents; i++)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split(';');
                    string surname = parts[0];
                    string name = parts[1];
                    int course = int.Parse(parts[2]);
                    double average = double.Parse(parts[3]);
                    Student student = new Student(surname, name, course, average);
                    Multi[i] = student; // 1D indexer
                }

                // Process 2D array of integers
                for (int i = 0; i < Multi.CountStudents; i++)
                {
                    string line = reader.ReadLine();
                    char[] delim = { ' ' };
                    string[] parts = line.Split(delim, StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < Multi.CountDays; j++)
                    {
                        int time = int.Parse(parts[j]);
                        Multi[i, j] = time; // 2D indexer
                    }
                }
            }
        }

        // Prints 1D container
        static void Print1D(string fv, MultiDimensionalContainer Students, string note = "")
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                string line = new string('-', 46);
                fr.WriteLine();
                fr.WriteLine(note);
                fr.WriteLine(line);
                fr.WriteLine(" No. Surname Name Course Online time (min.) ");
                fr.WriteLine(line);
                for (int i = 0; i < Students.CountStudents; i++)
                    fr.WriteLine(" {0}. {1} ", i + 1, Students[i].ToString());
                fr.WriteLine(line);
                fr.WriteLine();
            }
        }

        // Prints 2D container
        static void Print2D(string fv, MultiDimensionalContainer OnlineTimes, string note = "")
        {
            using (StreamWriter fr = new StreamWriter(fv, true))
            {
                fr.WriteLine("{0} in {1} days.", note, OnlineTimes.CountDays);
                fr.WriteLine();
                for (int i = 0; i < OnlineTimes.CountStudents; i++)
                {
                    fr.Write("{0,4:d}. ", i + 1);
                    for (int j = 0; j < OnlineTimes.CountDays; j++)
                        fr.Write("{0,3:d} ", OnlineTimes[i, j]);
                    fr.WriteLine();
                }
            }
        }

        // Wrapper method to print both
        static void Print(string fv, MultiDimensionalContainer Multi,
                          string note1 = "", string note2 = "")
        {
            Print1D(fv, Multi, note1);
            Print2D(fv, Multi, note2);
        }
    }
}
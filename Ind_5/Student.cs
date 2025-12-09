namespace Ind_5
{
    // Class to store data about single student
    internal class Student
    {
        // Auto-properties
        public string Surname { get; set; } // student surname
        public string Name { get; set; } // student name
        public int Course { get; set; } // course
        public double Average { get; set; } // learning average
        public int SpentTime { get; set; } // time spent online

        // Initializes data for student
        public Student(string surname = "", string name = "",
                       int course = 0, double average = 0.0)
        {
            this.Surname = surname;
            this.Name = name;
            this.Course = course;
            this.Average = average;
            this.SpentTime = 0;
        }

        // Prints data about single student
        public override string ToString()
        {
            string line;
            line = string.Format("{0,-8} {1, -10} {2,2:d} {3, 10:f2}",
                                 Surname, Name, Course, SpentTime);
            return line;
        }

        // Overloading operator for comparing 2 students (<=)
        public static bool operator <=(Student first, Student second)
        {
            return first.Course < second.Course ||
                   (first.Course == second.Course && first.SpentTime < second.SpentTime);
        }

        // Overloading operator for comparing 2 students (>=)
        public static bool operator >=(Student first, Student second)
        {
            return first.Course > second.Course ||
                   (first.Course == second.Course && first.SpentTime > second.SpentTime);
        }
    }
}
namespace Ind_5
{
    // 1D container class of students
    internal class StudentContainer
    {
        const int CMaxStudents = 100; // max number of students
        private Student[] Students; // student data

        // number of students (read-only property)
        public int countStudents { get; private set; }

        // Default constructor
        public StudentContainer(int countStudents = 0)
        {
            this.countStudents = countStudents;
            Students = new Student[CMaxStudents];
        }

        // Indexer (get, set)
        public Student this[int i]
        {
            get { return Students[i]; }
            set { Students[i] = value; }
        }

        // Adds new student to the end of array
        public void Add(Student student)
        {
            if (countStudents < CMaxStudents)
                Students[countStudents++] = student;
        }
    }
}
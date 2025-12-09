namespace Ind_5
{
    // Multidimensional (1D and 2D) container
    internal class MultiDimensionalContainer
    {
        private StudentContainer studentContainer;
        private OnlineTimeContainer onlineTimeContainer;

        // Default constructor
        public MultiDimensionalContainer(int countStudents = 0, int countDays = 0)
        {
            studentContainer = new StudentContainer(countStudents);
            onlineTimeContainer = new OnlineTimeContainer(countStudents, countDays);
        }

        // Auto - property: get number of students
        public int CountStudents
        {
            get { return studentContainer.countStudents; }
        }

        // Auto - property: get number of days
        public int CountDays
        {
            get { return onlineTimeContainer.countDays; }
        }

        // Indexer for 1D data
        public Student this[int i]
        {
            get { return studentContainer[i]; }
            set { studentContainer[i] = value; }
        }

        // Indexer for 2D data
        public int this[int i, int j]
        {
            get
            {
                return onlineTimeContainer[i, j];
            }
            set
            {
                onlineTimeContainer[i, j] = value;
            }
        }

        // Updates 1D student object container with actual values from 2D container
        public void Update()
        {
            for (int i = 0; i < studentContainer.countStudents; i++)
            {
                int sum = 0;
                for (int j = 0; j < onlineTimeContainer.countDays; j++)
                    sum = sum + onlineTimeContainer[i, j];

                Student student = studentContainer[i];
                student.SpentTime = sum;
                studentContainer[i] = student;
            }
        }

        // Sorts object container by course and online time
        public void Sort()
        {
            for (int i = 0; i < CountStudents - 1; i++)
            {
                int minnr = i;
                for (int j = i + 1; j < CountStudents; j++)
                    if (studentContainer[j] <= studentContainer[minnr])
                        minnr = j;

                // Swap in 1D container
                Student student = studentContainer[i];
                studentContainer[i] = studentContainer[minnr];
                studentContainer[minnr] = student;

                // Swap in 2D container to match
                onlineTimeContainer.Swap(i, minnr);
            }
        }

        // Calculates average time spent online for students in course C
        public double AverageOnlineTimeForCourse(int C)
        {
            double sum = 0;
            int count = 0;
            for (int i = 0; i < studentContainer.countStudents; i++)
                if (studentContainer[i].Course == C)
                {
                    count++;
                    sum = sum + studentContainer[i].SpentTime;
                }

            if (count != 0)
                return sum / count;
            else
                return 0;
        }

        // INDIVIDUAL TASK 5: Calculate how many bachelor students did not spend any time online
        public int CountStudentsWithZeroOnlineTime()
        {
            int count = 0;
            for (int i = 0; i < studentContainer.countStudents; i++)
            {
                // We check the SpentTime property which was updated by the Update() method
                if (studentContainer[i].SpentTime == 0)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
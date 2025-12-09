namespace Ind_5
{
    // 2D container class of time spent online
    internal class OnlineTimeContainer
    {
        const int CMaxStudents = 100; // max number of students
        const int CMaxDays = 30; // max number of days
        private int[,] WWW; // time spent online (2D array)

        // Properties for dimensions
        public int countStudents { get; private set; }
        public int countDays { get; private set; }

        // Constructor
        public OnlineTimeContainer(int countStudents = 0, int countDays = 0)
        {
            this.countStudents = countStudents;
            this.countDays = countDays;
            WWW = new int[CMaxStudents, CMaxDays];
        }

        // Indexer (get, set value in 2D array)
        public int this[int i, int j]
        {
            get
            {
                return WWW[i, j];
            }
            set
            {
                WWW[i, j] = value;
            }
        }

        // Swaps rows www1, www2 in 2D array
        public void Swap(int www1, int www2)
        {
            for (int j = 0; j < countDays; j++)
            {
                int d = WWW[www1, j];
                WWW[www1, j] = WWW[www2, j];
                WWW[www2, j] = d;
            }
        }
    }
}
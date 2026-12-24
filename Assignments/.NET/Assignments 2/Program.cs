namespace Assignment2._7
{
    public class ScoreBoard
    {
        private int[] scores = new int[6];
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= scores.Length)
                    throw new IndexOutOfRangeException("Invalid Score index");
                return scores[index];
            }
            set
            {
                if (index < 0 || index >= scores.Length)
                    throw new IndexOutOfRangeException("Invalid score index.");
                scores[index] = value;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ScoreBoard sb = new ScoreBoard();
            sb[0] = 90;
            sb[1] = 80;
            sb[2] = 75;
            sb[3] = 80;
            sb[4] = 92;
            sb[5] = 80;

            Console.WriteLine("ScoreBoard values: ");
            for(int itmp = 0; itmp < 6; itmp++)
            {
                Console.WriteLine(sb[itmp]);
            }

            //jagged array
            int[][] stdMarks = new int[3][];
            stdMarks[0] = new int[] { 80, 90, 72 };
            stdMarks[1] = new int[] { 80, 60 };
            stdMarks[2] = new int[] { 85, 92, 70 };

            Console.WriteLine("Jagged Array: ");

            for(int itmp = 0; itmp < stdMarks.Length; itmp++)
            {
                Console.Write($"Student {itmp + 1}: ");

                for(int jtmp = 0; jtmp < stdMarks[itmp].Length; jtmp++)
                {
                    Console.Write(stdMarks[itmp][jtmp] + " ");
                }
                Console.WriteLine();
            }

            int[] scores = { 75, 89, 97, 46, 62, 51 };
            Console.WriteLine("Sorted Scores");
            Array.Sort(scores);
            foreach(int score in scores)
            {
                Console.WriteLine(score);
            }

            //find
            int useFind = Array.Find(scores, x => x > 80);
            Console.WriteLine("First Score greater than 80: " + useFind);

            //rank
            Console.WriteLine("Array Length: " + scores.Length);
            Console.WriteLine("Array Rank: " + scores.Rank);

            //index from end
            Console.WriteLine("Last score: " + scores[^1]);
            //ranges
            Console.WriteLine("Ranges: 1...4");
            foreach (int score in scores[..4])
            {
                Console.WriteLine(score);
            }
            Console.WriteLine("Ranges: 4...");//beyond 4
            foreach (int score in scores[4..])
            {
                Console.WriteLine(score);
            }
        }

    }
}

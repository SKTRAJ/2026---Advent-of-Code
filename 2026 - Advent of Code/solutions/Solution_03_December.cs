namespace _2026___Advent_of_Code.solutions
{
    public class Solution_03_December
    {
        // 2D array [,], fill it up with the data
        // start from 1st row, left to right, if we have found a #, then we are searching for one to the right, every # we find to its right,
        // we check if it makes a square (has a left bottom and right bottom corner as well)
        // we continue from the last found # before we checked its squares

        readonly string _filePath;

        public Solution_03_December(string filePath)
        {
            _filePath = filePath;
        }

        public int SquareCount => CountSquares();


        private int CountSquares()
        {
            int count = 0;

            char[,] input = ReadInputMatrix();

            int rows = input.GetLength(0);
            int cols = input.GetLength(1);


            // rows
            for (int i = 0; i < rows; i++)
            {       // columns
                for (int j = 0; j < cols; j++)
                {
                    // top-left corner [i, j]
                    if (input[i, j] == '#')
                    {
                                    // starts from previous + 1
                        for (int r = j + 1; r < cols; r++)
                        {

                            // top-right corner [i, r]          // side = (r - j)
                            if (input[i, r] == '#')
                            {
                                int side = r - j;

                                // doesnt get out of bounds vertically
                                if ((i + side) < rows)
                                {
                                          // bottom-left               // bottom-right
                                    if (input[i + side, j] == '#' && input[i + side, r] == '#')
                                    {
                                        count++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return count;
        }


        private char[,] ReadInputMatrix()
        {
            string[] lines = File.ReadAllLines(_filePath);

            char[,] result = new char[lines.Length, lines[0].Length];

            for (int i = 0; i < lines.Length; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    result[i, j] = lines[i][j];
                }
            }

            return result;
        }

        /*
          
          
            PART 2    PART 2    PART 2    PART 2    PART 2    PART 2    PART 2    PART 2     
        
         
         */




    }
}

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



        public int NormalAndRotatedSquareCount => CalculateAllSquares();


        private int CalculateAllSquares()
        {
            char[,] input = ReadInputMatrix();

            List<(int x, int y)> hashtagCoords = GetHashtagCoords(input);

            int count = 0;

            int rows = input.GetLength(0);
            int cols = input.GetLength(1);

            // search for all '#'
            for (int x = 0; x < hashtagCoords.Count; x++)
            {
                // only search to the right, A -> B, B can't find A, but A already found B
                for (int y = x + 1; y < hashtagCoords.Count; y++)
                {
                    // found side's two points' coords
                    // FOR X and Y ITERATION  VARIABLES only used here
                    var A = hashtagCoords[x];
                    var B = hashtagCoords[y];

                    // vector coord from A to B
                    var sideVector = (x: B.x - A.x, y: B.y - A.y);

                    // normal vector
                    var normalVector = (x: -(sideVector.y), y: sideVector.x);

                    // calculated coordinates for assumed C and D points
                    // C = A + normal vector, D = B + normal vector (coords)
                    var C = (x: A.x + normalVector.x, y: A.y + normalVector.y);
                    var D = (x: B.x + normalVector.x, y: B.y + normalVector.y);

                    // make sure the new assumed points are inside the input
                    if (C.x < rows && C.y < cols && D.x < rows && D.y < cols &&
                        C.x >= 0   && C.y >= 0   && D.x >= 0   && D.y >= 0)
                    {
                        if (input[C.x, C.y] == '#' && input[D.x, D.y] == '#')
                        {
                            count++;
                        }
                    }
                }
            }
                                   // diagonals wont give good answer -> normal vector won't find a side
                                   // only one normal vector is counted, so we either go right 90° OR left 90° from all points
                                   // if we take clockwise, we only check for clockwise sides

            // 0 . A . . .     // in one square we find: A -> B(side, clockwise), D(diagonal)
            // 1 . . . . B                               B -> null
            // 2 . . . . .                               C -> A(side, clockwise), B(diagonal), D(side, counter-clockwise)
            // 3 C . . . .                               D -> B(side, counter-clockwise)
            // 4 . . . D .
                                              // in our search in one square we got 2 counts
                                              // we need to divide the count by 2

            return count / 2;
        }



        private List<(int x, int y)> GetHashtagCoords(char[,] input)
        {
            List<(int x, int y)> hashtagCoords = new List<(int x, int y)>();

            for (int i = 0; i < input.GetLength(0); i++)
            {
                for (int j = 0; j < input.GetLength(1); j++)
                {
                    if (input[i, j] == '#')
                    {
                        hashtagCoords.Add((i, j));
                    }
                }
            }

            return hashtagCoords;
        }



    }
}

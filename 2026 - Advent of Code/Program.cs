using _2026___Advent_of_Code.solutions;

namespace _2026___Advent_of_Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string startOfFilePath = "C:\\Users\\ekler\\source\\repos\\2026 - Advent of Code\\2026 - Advent of Code\\inputs\\";

            //
            // Solution - 01
            //

            // [SOLUTION] Part 1

            Solution_01_December solution01 = new Solution_01_December($"{startOfFilePath}input01.txt");

            Console.WriteLine("01_Solution Part 01: " + solution01.GetSolutionPartOne());

            // [SOLUTION] Part 2

            Console.WriteLine("01_Solution Part 02: " + solution01.GetSolutionPartTwo());
            
            Console.WriteLine();
            Console.WriteLine();



            //
            // Solution - 02
            //

            // [TEST] Part 1

            Solution_02_December testSolution02 = new Solution_02_December($"{startOfFilePath}testinput02.txt");

            Console.WriteLine("[TESTINPUT] 02_TestSolution Part 01: " + testSolution02.GetResultIntPartOne());

            // [SOLUTION] Part 1
            
            Solution_02_December solution02 = new Solution_02_December($"{startOfFilePath}input02.txt");

            Console.WriteLine("02_Solution Part 01: " + solution02.GetResultIntPartOne());

            Console.WriteLine();

            // [TEST] Part 2

            Console.WriteLine("[TESTINPUT] 02_TestSolution Part 02: " + testSolution02.GetResultIntPartTwo());

            // [SOLUTION] Part 2

            Console.WriteLine("02_Solution Part 02: " + solution02.GetResultIntPartTwo());

            Console.WriteLine();
            Console.WriteLine();



            //
            // Solution - 03
            //

            // [TEST] Part 1

            Solution_03_December testSolution03 = new Solution_03_December($"{startOfFilePath}testinput03.txt");

            Console.WriteLine("[TESTINPUT] 03_TestSolution Part 01: " + testSolution03.SquareCount);

            // [SOLUTION] Part 1

            Solution_03_December solution03 = new Solution_03_December($"{startOfFilePath}input03.txt");

            Console.WriteLine("[SOLUTION] 03_Solution Part 01: "+ solution03.SquareCount);

            Console.WriteLine();

            // [TEST] Part 2

            Console.WriteLine("[TESTINPUT] 03_TestSolution Part 02: " + testSolution03.NormalAndRotatedSquareCount);

            // [SOLUTION] Part 2

            Console.WriteLine("[SOLUTION] 03_Solution Part 02: " + solution03.NormalAndRotatedSquareCount);



            //
            // Solution - 04
            //

            



            // End
            Console.ReadKey();
        }
    }
}

using _2026___Advent_of_Code.solutions;

namespace _2026___Advent_of_Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Solution - 01

            Solution_01_December solution01 = new Solution_01_December("C:\\Users\\ekler\\source\\repos\\2026 - Advent of Code\\2026 - Advent of Code\\inputs\\input01.txt");

            Console.WriteLine("01_Solution Part 01: " + solution01.GetSolutionPartOne());
            Console.WriteLine("01_Solution Part 02: " + solution01.GetSolutionPartTwo());
            Console.WriteLine();

            // Solution - 02

            Solution_02_December testSolution02 = new Solution_02_December("C:\\Users\\ekler\\source\\repos\\2026 - Advent of Code\\2026 - Advent of Code\\inputs\\testinput02.txt");

            Console.WriteLine("[TESTINPUT] 02_TestSolution Part 01: " + testSolution02.GetResultIntPartOne());

            Solution_02_December solution02 = new Solution_02_December("C:\\Users\\ekler\\source\\repos\\2026 - Advent of Code\\2026 - Advent of Code\\inputs\\input02.txt");

            Console.WriteLine("02_Solution Part 01: " + solution02.GetResultIntPartOne());







            Console.ReadKey();
        }
    }
}

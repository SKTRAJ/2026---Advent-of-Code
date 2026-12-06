using System;
using System.Collections.Generic;
using System.Text;

namespace _2026___Advent_of_Code.solutions
{
    public class Solution_02_December
    {
        // roygbv, initial position on r
        // modulo probably needed (could be more optimal)

        readonly string _filepath;
        readonly string _pattern = "roygbv";

        public Solution_02_December(string filepath)
        {
            _filepath = filepath;
        }

        public int GetResultIntPartOne()
        {
            return CalculateStepCount();
        }


        private string ReadInputString()
        {
            string input = File.ReadAllText(_filepath);

            return input.Replace(" ", "")
                        .Replace("\r", "")
                        .Replace("\n", "");
        }

        private int CalculateStepCount()
        {
            int stepCount = 0;

            // first letter is not checked initially, it will fall into the else branch and gets incremented on the first iteration
            int currentPatternIndex = 0;

            string input = ReadInputString();

            foreach (char c in input)
            {
                
                // do while, so if it finds it instantly it still gets 1 stepCount and moves the currentPatternCount
                do
                {

                    stepCount++;

                    // checked the last letter, we go back to the beginning of the pattern
                    if (currentPatternIndex == (_pattern.Length - 1))
                    {
                        // now we check the first one as well
                        currentPatternIndex = 0;
                    }
                    else
                    {
                        currentPatternIndex++;
                    }

                } while (c != _pattern[currentPatternIndex]);

            }

            return stepCount;
        }


    }
}

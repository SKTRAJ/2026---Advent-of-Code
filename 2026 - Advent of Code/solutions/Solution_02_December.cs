using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace _2026___Advent_of_Code.solutions
{
    public class Solution_02_December
    {
        // roygbv, initial position on r
        // first part could also use modulo for more optimal solution, as in part two

        readonly string _filepath;
        readonly string _pattern = "roygbv";

        public Solution_02_December(string filepath)
        {
            _filepath = filepath;
        }

        public int GetResultIntPartOne()
        {
            return CalculateStepCount(ReadInputString());
        }


        private string ReadInputString()
        {
            string input = File.ReadAllText(_filepath);

            return input.Replace(" ", "")
                        .Replace("\r", "")
                        .Replace("\n", "");
        }

        private int CalculateStepCount(string input)
        {
            int stepCount = 0;

            // first letter is not checked initially, it will fall into the else branch and gets incremented on the first iteration
            int currentPatternIndex = 0;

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

        /*
          
                PART 2  PART 2  PART 2  PART 2  PART 2  PART 2
          
         */

        public int GetResultIntPartTwo()
        {
            return CalculateStepCount(GetRearrangedString());
        }


        // starts at 'r'
        // readonly string _pattern = "roygbv";

        private string GetRearrangedString()
        {
            Dictionary<char, int> letterCounts = GetLetterCounts();

            // starts from 'r'
            char currentLetter = 'r';

            StringBuilder result = new StringBuilder();

            int remainingLetters = letterCounts.Values.Sum();

            // "roygbv"
            while (remainingLetters > 0)
            {
                // if there is a z in it -> problems
                char bestLetter = 'z';
                int maxDistance = -1;

                foreach (char c in letterCounts.Keys)
                {

                    // letters, which are empty, we skip to next foreach iteration
                    if (letterCounts[c] == 0)
                    {
                        continue;
                    }

                    int currentDistance = GetDistanceInPattern(currentLetter, c);

                    if (currentDistance > maxDistance)
                    {
                        maxDistance = currentDistance;
                        bestLetter = c;
                    }

                }

                result.Append(bestLetter);

                remainingLetters--;

                letterCounts[bestLetter]--;

                currentLetter = bestLetter;

            }

            return result.ToString();
        }

        private Dictionary<char, int> GetLetterCounts()
        {
            string input = ReadInputString(); // filepath in constructor

            Dictionary<char, int> letterCounts = input.GroupBy(x => x)
                                                      .ToDictionary(x => x.Key, x => x.Count());

            return letterCounts;
        }


        // readonly string _pattern = "roygbv";
        private int GetDistanceInPattern(char fromLetter, char toLetter)
        {
            int fromIndex = GetIndexInPattern(fromLetter);
            int toIndex = GetIndexInPattern(toLetter);

            // + _pattern.Length, so it won't be negative, because largest negative difference can be -5 (eg. from 5 to 0, where the pattern length is 5),
            
            // which would give -5,

            // but we need 1, Abs() is not good, because it would be 5, so we add the modulo number, so it will be positive on every occasion.

            // and it doesnt interfere with the result.

            int distance = ((toIndex - fromIndex) + _pattern.Length) % _pattern.Length;


            // Exception: same letter -> max distance
            if (distance == 0)
            {
                return _pattern.Length;
            }

            return distance;
        }

        private int GetIndexInPattern(char letter)
        {
            //switch (letter)
            //{
            //    case 'r': return 0;
            //    case 'o': return 1;
            //    case 'y': return 2;
            //    case 'g': return 3;
            //    case 'b': return 4;
            //    case 'v': return 5;
            //    default: throw new NotImplementedException();
            //}

            return _pattern.IndexOf(letter);
        }
    }
}

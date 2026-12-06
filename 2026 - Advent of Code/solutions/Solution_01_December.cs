namespace _2026___Advent_of_Code.solutions
{
    public class Solution_01_December
    {
        // input: filepath, IDs (int) by lines
        // output: three most common IDs, these IDs multiplied
        // Idea: Dictionary<id, count>, Sort and Take 3

        string _filePath;


        public Solution_01_December(string filepath)
        {
            this._filePath = filepath;
        }


        // returns the solution int
        public int GetSolutionPartOne()
        {
            return GetThreeMostFrequentIdsAndMultiply();
        }

        public int GetSolutionPartTwo()
        {
            return GetThreeLeastFrequentIdsAndMultiply();
        }

        // finds the three most frequent IDs and multiplies them together
        private int GetThreeMostFrequentIdsAndMultiply()
        {
            Dictionary<int, int> idCounts = ReadInputAndConvertToDictionary();

            var maxIds = idCounts.OrderByDescending(x => x.Value)
                                 .Take(3)
                                 .Select(x => x.Key);

            int result = 1;

            foreach (var max in maxIds)
            {
                result *= max;
            }

            return result;
        }

        // TODO: Code repetition (GetThreeMostFrequentIdsAndMultiply(), GetThreeLeastFrequentIdsAndMultiply())

        // finds the three least frequent IDs and multiplies them together
        private int GetThreeLeastFrequentIdsAndMultiply()
        {
            Dictionary<int, int> idCounts = ReadInputAndConvertToDictionary();

            var minIds = idCounts.OrderBy(x => x.Value)
                                 .Take(3)
                                 .Select(x => x.Key);

            int result = 1;

            foreach (var min in minIds)
            {
                result *= min;
            }

            return result;
        }

        // reads the input file and convert it to a Dictionary<int IDs, int Count>
        private Dictionary<int, int> ReadInputAndConvertToDictionary()
        {

            if (!string.IsNullOrWhiteSpace(_filePath))
            {
                Dictionary<int, int> idCounts = new Dictionary<int, int>();

                string[] inputs;


                try
                {
                    inputs = File.ReadAllLines(_filePath);
                }
                catch (Exception ex)
                {
                    throw new Exception("Invalid filepath/Cannot read the file.", ex);
                }


                for (int i = 0; i < inputs.Length; i++)
                {
                    int id = int.Parse(inputs[i]);

                    if (idCounts.ContainsKey(id))
                    {
                        // if id already in Dictionary, it adds to the count
                        idCounts[id]++;
                    }
                    else
                    {
                        idCounts.Add(id, 1);
                    }

                }

                return idCounts;

            }
            else
            {
                throw new ArgumentException("Empty filepath.");
            }

        }


    }
}

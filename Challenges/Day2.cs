using System.Globalization;

namespace adventCal.Challenges {
    public class Day2 {

        static string rawData = File.ReadAllText(@"..\\..\\..\\Data\\Day2.txt");
        IEnumerable<string[]> data = rawData.Split(',').Select(s => s.Split("-"));
        double result = 0;

        private int Mod(int a, int b) {
            return (a % b + b) % b;
        }

        public void One() {
            // find any twice repeating sequence in the ID ranges - ie. ID range 11 to 22, has two invalid IDs -> 11, and 22.
            foreach (string[] range in data) {
                // loop through all IDs in range
                double first = double.Parse(range[0]);
                double last = double.Parse(range[1]);

                for (double i = first; i <= last; i++) {
                    if (i < 11) continue; // no repeats prior to this

                    string current = i.ToString("#");

                    if (current.Length % 2 == 1) continue; // odd number of digits

                    // cut IDs in half and see if they repeat twice
                    int halfIdx = current.Length / 2;
                    (string h1, string h2) = (current[0..halfIdx], current[(halfIdx)..]);

                    //Console.WriteLine($"{h1} and {h2}");

                    if (h1.Length != h2.Length) continue; // cannot repeat

                    if (h1 == h2) result += i;
                }
            }

            Console.WriteLine(result);
        }

        public void Two() {
            /* an ID is invalid if it is made only of some sequence of digits repeated 
             * at least twice. So, 12341234 (1234 two times), 123123123 (123 three times), 
             * 1212121212 (12 five times), and 1111111 (1 seven times) are all invalid IDs.
             */

            List<double> allNums = new();
            List<double> repeatingNums = new();
            List<List<string>> repeatingNumsArr = new();

            foreach (string[] range in data) {
                // loop through all IDs in range
                double first = double.Parse(range[0]);
                double last = double.Parse(range[1]);

                for (double i = first; i <= last; i++) {
                    if (i < 11) continue; // no repeats prior to this

                    allNums.Add(i);
                    string current = i.ToString();

                    // loop and find each sub number that is as long as a half
                    for (int j = 0; j < current.Length / 2; j++) {
                        
                        int sectionLength = j + 1;
                        int numOfSections = current.Length / sectionLength;
                        bool isEven = int.IsEvenInteger(sectionLength);
                        
                        if (sectionLength != 1 && (numOfSections * sectionLength) != current.Length) continue;

                        List<string> nums = new();

                        for (int k = 0; k < numOfSections; k++) {

                            nums.Add(current.Substring(k * sectionLength, sectionLength));
                        }

                        if (nums.Count() > 1 && nums.Skip(1).All(o => o == nums.First())) {
                            // if all match, its invalid ID
                            //Console.WriteLine($"All match: [ {string.Join(", ", nums.ToArray())} ] - adding {i} to result");

                            repeatingNums.Add(i);
                            repeatingNumsArr.Add(nums);
                            result += i;
                            break;
                        }
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}

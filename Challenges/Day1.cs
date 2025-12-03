using adventCal.Util.Extensions;

namespace adventCal.Challenges {
    public class Day1 {
        // The actual password is the number of times the dial is left pointing at 0 after any rotation in the sequence
        // The dial starts at 50

        public void One() {
            
            int totalZeros = 0;
            int currentDigit = 50;
            string[] data = File.ReadAllLines(@"..\\..\\..\\Data\\Day1.txt");

            foreach (string line in data) { 
                int dir = line[0] == 'R' ? 1 : -1;
                int moves = int.Parse(line[1..]);

                Console.WriteLine($"Moving dial (currently at {currentDigit}) - {(dir == 1 ? "increasing" : "decreasing")} by {moves}");

                if (dir == 1) IncreaseNumber(ref currentDigit, moves);
                else DecreaseNumber(ref currentDigit, moves);



                if (currentDigit.IsZero()) totalZeros++;
            }

            Console.WriteLine($"The total times the dial was set to zero was: {totalZeros}");
        }

        public void Two() {
            int totalZeros = 0;
            int currentDigit = 50;
            string[] data = File.ReadAllLines(@"..\\..\\..\\Data\\Day1.txt");

            foreach (string line in data) {
                int dir = line[0] == 'R' ? 1 : -1;
                int moves = int.Parse(line[1..]);

                Console.WriteLine($"current digit: {currentDigit}");

                while (moves != 0) {

                    currentDigit += dir;

                    if (currentDigit >= 100) currentDigit = 0;
                    else if (currentDigit < 0) currentDigit = 99;

                    if (currentDigit.IsZero()) totalZeros++;

                    moves -= Math.Abs(dir);
                }
            }

            Console.WriteLine($"The total times the dial was set to zero was: {totalZeros}");
        }


        #region PRIVATE UTIL
        
        /// <summary>
        /// Use to increase a number by an increment, wrapping around if it goes over the limit
        /// </summary>
        /// <param name="number"></param>
        /// <param name="increment"></param>
        public static void IncreaseNumber(ref int number, int increment) {
            number += increment;
            while (number >= 100) {
                number -= 100;
            }
        }

        public static void DecreaseNumber(ref int number, int decrement) {
            number -= decrement;
            while (number < 0) {
                number += 100;
            }
        } 
        #endregion

    }
}
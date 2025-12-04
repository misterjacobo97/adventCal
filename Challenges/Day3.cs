namespace adventCal.Challenges {
    public class Day3 {

        string[] data = File.ReadAllLines(@"..\\..\\..\\Data\\Day3.txt");

        public void One() {
            int result = 0;

            foreach (string item in data) {
                string bank = item.TrimEnd().TrimStart();
                string num = "";

                int leftIdx = 0;
                int rightIdx = bank.Length - 1;

                // check from left to right (minus the last item) for the biggest, and pick the left most one
                for (int i = 0; i < bank.Length - 1; i++) {

                    if (bank[i] > bank[leftIdx]) leftIdx = i;

                    if (bank[i] == '9') break;
                }

                // check from left to right from the leftIdx for the biggest, and pick the right most one

                for (int i = leftIdx + 1; i < bank.Length - 1; i++) {

                    if (bank[i] > bank[rightIdx]) rightIdx = i;

                    if (bank[i] == '9') break;
                }

                num = string.Concat(bank[leftIdx].ToString(), bank[rightIdx].ToString());

                Console.WriteLine($"in bank {string.Join("", bank)} the biggest joltage is {num}");

                result += int.Parse(num);
            }

            Console.WriteLine(result);
        }

        public void Two() {
            double result = 0;
            string[] datatest =
                ["987654321111111",
                "811111111111119",
                "234234234234278",
                "818181911112111"];
            


            foreach (string item in data) {
                string bank = item.TrimEnd().TrimStart();

                string num = "";

                int leftIdx = 0;
                int currentIdx;

                string selectedString = "";

                Console.WriteLine(bank);

                // loop over to find 12 digits
                for (int d = 11; d >= 0; d--) {

                    currentIdx = bank.Length - 1 - d;

                    for (int i = currentIdx; i >= leftIdx; i--) {
                        if ( int.Parse(bank[i].ToString()) >= int.Parse(bank[currentIdx].ToString())) {
                            currentIdx = i;
                        }
                    }

                    num = num.Insert(num.Length, bank[currentIdx].ToString());

                    for (int s = selectedString.Length; s < currentIdx; s++) selectedString = selectedString.Insert(s, " "); 
                    selectedString = selectedString.Insert(currentIdx, bank[currentIdx].ToString());

                    leftIdx = currentIdx + 1;
                }

                Console.WriteLine(selectedString);
                result += double.Parse(num);
            }

            Console.WriteLine(result);
        }
    }
}

namespace Puzzles {
    public class Day5 {
        static StreamReader reader = new("./Data/Day5.txt");
        string Data = reader.ReadToEnd();

        List<string[]> instructions = new List<string[]>();
        List<string[]> updates = new List<string[]>();

        public void one(){
            foreach (string rule in Data.Trim().Split("\n\r\n")[0].Split("\r\n")){
                instructions.Add(rule.Split('|'));
            }

            foreach (string pages in Data.Trim().Split("\n\r\n")[1].Split("\r\n")){
                updates.Add(pages.Split(","));
            }

            List<string[]> correctUpdates = new List<string[]>();

            // loop through each update
            for (int i = 0; i < updates.Count; i++){
                bool isCorrect = true;
                
                // check through updates
                for (int j = 0; j < updates[i].Length; j++){
                    // if already incorrect, break
                    if (!isCorrect) break;

                    // check through the rules
                    instructions.ForEach(set => {
                        // if already incorrect, return
                        if (!isCorrect) {
                            return;
                        }

                        // compare to the first digit of each rule
                        if (set[0] == updates[i][j] && updates[i].Contains(set[1])){
                            

                            int prior = j;
                            int post = Array.IndexOf(updates[i], set[1]);

                            if (prior > post){
                                isCorrect = false;
                            }

                        }
                    });
                }

                // add to list if is correct
                if (isCorrect){
                    correctUpdates.Add(updates[i]);
                }
            }

            // add middle num of each correct update
            int sum = 0;

            correctUpdates.ForEach(u => {
                sum += int.Parse(u[(u.Length - 1) / 2]);
            });

            Console.WriteLine(sum);
        }
    }

}
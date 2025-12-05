using System.Numerics;

namespace adventCal.Challenges {
    public class Day4 {

        static string[] data = File.ReadAllLines(@"..\\..\\..\\Data\\Day4.txt");
        static string testData = "..@@.@@@@.\r\n@@@.@.@.@@\r\n@@@@@.@.@@\r\n@.@@@@..@.\r\n@@.@@@@.@@\r\n.@@@@@@@.@\r\n.@.@.@.@@@\r\n@.@@@.@@@@\r\n.@@@@@@@@.\r\n@.@.@@@.@.";


        public void One() {
            string[] rows = data;

            int result = 0;


            for (int y = 0; y < rows.Length; y++) {
                Vector2[] directions = [
                    new(-1,-1), new(0,-1), new(1,-1), 
                    new(-1, 0), new(1, 0), 
                    new(-1,1), new(0,1), new(1,1)];

                for (int x = 0; x < rows[0].Length; x++) {
                    int totalNeighbours = 0;

                    if (rows[y][x] != '@') continue; // skip non @ symbols

                    foreach (Vector2 direction in directions) {
                        int newX = x + (int)direction.X;
                        int newY = y + (int)direction.Y;

                        if (newX < 0 || newX > rows[0].Length - 1) continue; // is X out of bounds
                        if (newY < 0 || newY > rows.Length - 1) continue; // is Y out of bounds

                        if (rows[y + (int)direction.Y][x + (int)direction.X] == '@') totalNeighbours += 1;
                    }

                    if (totalNeighbours < 4) {
                        result += 1;
                    }
                }
            }

            Console.WriteLine(result);
        }

        public void Two() {
            char[][] rows = data
                 //.Split("\r\n")
                 .Select(line => line.ToCharArray())
                 .ToArray();

            int result = 0;
            Vector2[] directions = [
                    new(-1,-1), new(0,-1), new(1,-1),
                    new(-1, 0), new(1, 0),
                    new(-1,1), new(0,1), new(1,1)];

            List<Vector2> justRemoved = new();

            // if just removed any rolls, go again
            while (result == 0 || justRemoved.Count() != 0) {
                foreach (Vector2 vector in justRemoved) {
                    rows[(int)vector.Y][(int)vector.X] = '.';
                }

                // clear items in just removed
                justRemoved.Clear();

                for (int y = 0; y < rows.Length; y++) {

                    for (int x = 0; x < rows[0].Length; x++) {
                        int totalNeighbours = 0;

                        if (rows[y][x] != '@') continue; // skip non @ symbols

                        foreach (Vector2 direction in directions) {
                            int newX = x + (int)direction.X;
                            int newY = y + (int)direction.Y;

                            if (newX < 0 || newX > rows[0].Length - 1) continue; // is X out of bounds
                            if (newY < 0 || newY > rows.Length - 1) continue; // is Y out of bounds

                            if (rows[y + (int)direction.Y][x + (int)direction.X] == '@') totalNeighbours += 1;
                        }

                        if (totalNeighbours < 4) {
                            result += 1;
                            justRemoved.Add(new Vector2(x, y));
                        }
                    }


                }
            }

            Console.WriteLine(result);
        }

    }
}
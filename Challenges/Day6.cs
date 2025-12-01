using System.Numerics;

namespace Puzzles {
    public class Day6 {
        static StreamReader reader = new("./Data/Day6.txt");
        string Data = reader.ReadToEnd();
        
        enum DIR {
            RIGHT, DOWN, LEFT, UP
        };

        Dictionary<DIR, Vector2> directions = new Dictionary<DIR, Vector2>{
            {DIR.UP, new Vector2(0, -1)},
            {DIR.RIGHT, new Vector2(1, 0)},
            {DIR.DOWN, new Vector2(0, 1)},
            {DIR.LEFT, new Vector2(-1, 0)},
        };



        public void one(){
            List<string> Rows = new List<string>();

            Vector2 guardPos = Vector2.Zero;
            DIR currentDir = DIR.UP;

            bool guardExited = false;

            List<Vector2> visitedTiles = new List<Vector2>();

            foreach(string col in Data.Trim().Split("\r\n")){
                Rows.Add(col);

                if (guardPos == Vector2.Zero){
                    for(int i = 0; i < col.Length; i++){
                        if (col[i] == '^'){
                            guardPos.Y = (int)Rows.IndexOf(col);
                            guardPos.X = i;

                            visitedTiles.Add(guardPos);
                        }
                    }
                }
            }

            while (!guardExited){
                int result = GetNextTile(Rows, guardPos, currentDir);

                // if off map
                if (result == -1){
                    guardExited = true;
                }

                // if obstacle
                else if (result == 1){
                    currentDir = CycleDirection(currentDir);
                }

                // if free tile
                else {
                    guardPos += directions[currentDir];

                    Console.WriteLine(guardPos);

                    if (!visitedTiles.Contains(guardPos)){
                        visitedTiles.Add(guardPos);
                    }

                }
            }

            Console.WriteLine(visitedTiles.Count);
        
        }

        private DIR CycleDirection(DIR currentDir){
            switch (currentDir){
                case DIR.UP:
                    return DIR.RIGHT;
                case DIR.RIGHT:
                    return DIR.DOWN;
                case DIR.DOWN:
                    return DIR.LEFT;
                case DIR.LEFT:
                    return DIR.UP;
                default:
                    return currentDir; // redundant
            }
        }

        private int GetNextTile(List<string> matrix, Vector2 currentTile, DIR direction){
            /*
                if returns -1, next tile is off them map 
                else if 1, its obstacle,
                else if 0, its open
            */
            Vector2 nextTile = currentTile + directions[direction];
            
            if (matrix.ElementAtOrDefault((int)nextTile.Y) == null){
                return -1;
            }

            if (
                nextTile.X > matrix.ElementAt((int)currentTile.Y).Length - 1  
                || nextTile.X < 0
            ){
                return -1;
            }

            if (matrix.ElementAt((int)nextTile.Y)[(int)nextTile.X] == '#'){
                return 1;
            }

            return 0;
        }
    }
}
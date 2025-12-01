

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Puzzles {
    public class Day4 {
        static StreamReader reader = new("./Data/Day4.txt");
        string Data = reader.ReadToEnd();

        static string pattern = "(?=(XMAS|SAMX))";

        public void one(){
            int sum = 0;
            
            // GET HORIZONTAL COUNT
            Regex regexMatches = new Regex(pattern);

            foreach (Match match in regexMatches.Matches(Data)) {
                sum ++;
            }

            // GET VERTICAL COUNT
            List<string> Columns = new List<string>();

            foreach (string row in Data.Trim().Split("\r\n")){
                for (int i = 0; i < row.Length; i++){
                    if (Columns.ElementAtOrDefault(i) == null){
                        Columns.Add(row[i].ToString());
                    } else {
                        Columns[i] += row[i].ToString();
                    }
                }
            }

            foreach (string col in Columns){
                foreach (Match match in regexMatches.Matches(col)){
                    sum ++;
                }
            }

            // REUSABLE LIST
            List<string> rows = new List<string>();

            foreach (string row in Data.Trim().Split('\n')){
                rows.Add(row.Replace('\r',' ').Trim());
            }

            // GET DIAGONAL COUNT - LEFT RIGHT
            List<string> diagonals = new List<string>();

            int indexCounter = 0;
            int rowCounter = 0;

            // starting top left to right
            for (int i = 0; i < rows[0].Length; i++){
                indexCounter = i;

                diagonals.Add(rows[rowCounter][i].ToString());
                while (indexCounter > 0){
                    indexCounter--;
                    rowCounter++;

                    if (rowCounter < rows.Count){
                        diagonals[i] += rows[rowCounter][indexCounter].ToString();
                    }

                }

                rowCounter = 0;
            }

            // then top right to bottom right
            for (int i = 1; i < rows.Count; i++){
                rowCounter = i;
                indexCounter = rows[0].Length - 1;

                diagonals.Add(rows[rowCounter][indexCounter].ToString());

                while (rowCounter < rows.Count){
                    rowCounter++;
                    indexCounter --;
                    
                    if (rowCounter < rows.Count){
                        diagonals[diagonals.Count - 1] += rows[rowCounter][indexCounter].ToString();
                    }
                }
                
            }

            foreach(string diagonal in diagonals){
                foreach (Match match in regexMatches.Matches(diagonal)){
                    sum ++;
                }
                Console.WriteLine(diagonal);
            }

            // GET DIAGONAL COUNT - RIGHT LEFT
            // just reverse the string and go again
            List<string> reversedRows = new List<string>();

            diagonals.Clear();

            foreach (string row in rows){
                reversedRows.Add(Reverse(row));
            }

            indexCounter = 0;
            rowCounter = 0;

            // starting top left to right
            for (int i = 0; i < reversedRows[0].Length; i++){
                indexCounter = i;

                diagonals.Add(reversedRows[rowCounter][i].ToString());
                while (indexCounter > 0){
                    indexCounter--;
                    rowCounter++;

                    if (rowCounter < reversedRows.Count){
                        diagonals[i] += reversedRows[rowCounter][indexCounter].ToString();
                    }

                }

                rowCounter = 0;
            }

            // then top right to bottom right
            for (int i = 1; i < reversedRows.Count; i++){
                rowCounter = i;
                indexCounter = reversedRows[0].Length - 1;

                diagonals.Add(reversedRows[rowCounter][indexCounter].ToString());

                while (rowCounter < reversedRows.Count){
                    rowCounter++;
                    indexCounter --;
                    
                    if (rowCounter < reversedRows.Count){
                        diagonals[diagonals.Count - 1] += reversedRows[rowCounter][indexCounter].ToString();
                    }
                }
                
            }

            foreach(string diagonal in diagonals){
                foreach (Match match in regexMatches.Matches(diagonal)){
                    sum ++;
                }
                Console.WriteLine(diagonal);
            }
            Console.WriteLine(sum);
        }


        public static string Reverse( string s ) {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        public void two(){
            // find 2 "MAS" in the shape of an X
            int sum = 0;

            List<string> rows = new List<string>();

            foreach (string row in Data.Trim().Split('\n')){
                rows.Add(row.Replace('\r',' ').Trim());
            }

            for (int i = 1; i < rows.Count - 1; i++){
                for (int j = 1; j < rows[i].Length - 1; j++){
                    if (rows[i][j] == 'A'){
                        string lineOne = rows[i - 1][j - 1] + "A" + rows[i + 1][j + 1];
                        string lineTwo = rows[i - 1][j + 1] + "A" + rows[i + 1][j - 1];

                        if (lineOne == "MAS" || lineOne == "SAM"){
                            if (lineTwo == "MAS" || lineTwo == "SAM"){
                                sum++;
                            }
                        }
                    }
                }
            }
            Console.WriteLine(sum);
        }

    }
}
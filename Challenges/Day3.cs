

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Puzzles {
    public class Day3 {

        static StreamReader reader = new("./Data/Day3.txt");
        string Data = reader.ReadToEnd();

        static string pattern = "mul\\([0-9]*\\,[0-9]*\\)";
        
        public void one(){
            int product = 0;

            Regex regexMatches = new Regex(pattern);
            foreach (Match match in regexMatches.Matches(Data)){
                // get the 2 numbers
                string[] result = match.ToString().Replace("mul(", "").Replace(")", "").Split(",");

                // add the product
                product += Mul(int.Parse(result[0]), int.Parse(result[1]));
    
            }

            Console.WriteLine(product);
        }

        public void two(){
            pattern = "mul\\([0-9]*\\,[0-9]*\\)|do\\(\\)|don\\'t\\(\\)";

            int product = 0;
            bool active = true;

            Regex regexMatches = new Regex(pattern);
            foreach (Match match in regexMatches.Matches(Data)){
                if (match.ToString().Contains("don")){
                    active = false;
                }

                else if (match.ToString().Contains("do")){
                    active = true;
                }

                else if (active){
                    // get the 2 numbers
                    string[] result = match.ToString().Replace("mul(", "").Replace(")", "").Split(",");

                    // add the product
                    product += Mul(int.Parse(result[0]), int.Parse(result[1]));
                }

                
            }

            Console.WriteLine(product);

        }

        private int Mul(int a, int b){
            return a * b;
        }

    }
}
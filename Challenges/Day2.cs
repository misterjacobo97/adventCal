

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Puzzles {
    public class Day2 {

        static StreamReader reader = new("./Data/Day2.txt");
        string Data = reader.ReadToEnd();
        
        public void one(){
            string[] levels = Data.Split("\r\n");
            int safeReportCount = 0;

            foreach (string level in levels){
                // whole string rows - "1 2 3 4 5 6"
                
                string[] preIntArray = level.Split(" ");
                List<int> intArray = new List<int>();

                foreach (string preInt in preIntArray){
                    intArray.Add(int.Parse(preInt));
                }
                
                if (IsArrayOrdered(intArray) == true){
                    safeReportCount++;
                }

                intArray = [];
            }

            Console.WriteLine(safeReportCount);
        }

        public void two(){
            string[] levels = Data.Split("\r\n");
            int safeReportCount = 0;

            foreach (string level in levels){
                // whole string rows - "1 2 3 4 5 6"
                
                string[] preIntArray = level.Split(" ");
                List<int> intArray = new List<int>();

                foreach (string preInt in preIntArray){
                    intArray.Add(int.Parse(preInt));
                }
                


                if (IsArrayOrdered(intArray) == true){
                    safeReportCount++;
                }
                else {
                    Console.WriteLine("not ordered - trying to remove items." + " array size " + intArray.Count);
                    for (int i = 0; i < intArray.Count; i++){
                        List<int> reducedInArray = new List<int>(intArray);
                        reducedInArray.RemoveAt(i);

                        Console.WriteLine("removed index " + i + ", new size is " + reducedInArray.Count);

                        if (IsArrayOrdered(reducedInArray) == true){
                            safeReportCount++;
                            break;
                        }
                    }
                }

                intArray = [];
            }

            Console.WriteLine(safeReportCount);
        }

        private bool IsArrayOrdered(List<int> array){

            int direction = 0;
            for (int i = 0; i < array.Count; i++){
                if (i == array.Count-1){
                    Console.WriteLine("Last digit reached, list " + array.ToString() + " was ordered");

                    return true;
                }
                
                if (array[i] == array[i + 1]){
                    // Console.WriteLine(array[i] + " and " + array[i + 1] + " are the same");
                    return false;
                }
                if (Math.Abs(array[i] - array[i+1]) > 3) {
                    // Console.WriteLine(array[i] + " and " + array[i + 1] + " are more than 3 away");
                    return false;
                }

                if (i == 0){
                    // first index sets the expectation for the rest of the array
                    if (array[0] < array[1]){
                        // Console.WriteLine(array[i] + " and " + array[i + 1] + " make array be assumed ascending");
                        direction = 1; // assumed ascending
                    }
                    else if (array[0] > array[1]){
                        // Console.WriteLine(array[i] + " and " + array[i + 1] + " make array be assumed descending");
                        direction = -1; // assumed descending
                    }
                }

                else {
                    if (
                        direction == -1
                        && array[i] < array[i + 1]
                    ){
                        // Console.WriteLine(array[i] + " and " + array[i + 1] + " are ascending but assumption was " + direction);

                        return false;
                    }

                    else if (
                        direction == 1
                        && array[i] > array[i + 1]
                    ){
                        // Console.WriteLine(array[i] + " and " + array[i + 1] + " are descending but assumption was " + direction);

                        return false;
                    }
                }
            }
            
            Console.WriteLine("array ordered!");
            return true;
        }
    }
}


using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Puzzles {
    public class Day1 {
        public void one(string stringFile){
            List<int[]> Lists = GetNumberLists(stringFile);
            
            int[] rightList = SortListToIncreasing(Lists[0]);
            int[] leftList = SortListToIncreasing(Lists[1]);

            int totalDistance = 0;

            for (int i = 0; i < rightList.Length; i++){
                Console.WriteLine(leftList[i] + " " + rightList[i]);
                totalDistance += GetDistanceTo(leftList[i], rightList[i]);
            }

            Console.WriteLine(totalDistance);
        }

        public void two(string stringFile){
            List<int[]> Lists = GetNumberLists(stringFile);
            
            int[] rightList = SortListToIncreasing(Lists[0]);
            int[] leftList = SortListToIncreasing(Lists[1]);

            int similarityScore = 0;

            foreach (int i in leftList){
                similarityScore += i * CountNumberOfAppearances(i, rightList);
            }

            Console.WriteLine(similarityScore);
        }

        private int CountNumberOfAppearances(int number, int[] haystack){
            int count = 0;
            foreach (int i in haystack){
                if (number == i){
                    count++;
                }
            }

            return count;
        }

        List<int[]> GetNumberLists(string numberString){
            string[] split = numberString.Split('\n');

            int[] leftList = new int[split.Length];
            int[] rightList = new int[split.Length];

            for (int i = 0; i < split.Length; i++){
                string[] formatted = split[i].Trim().Split(" ");

                leftList[i] = (int.Parse(formatted[0]));
                    
                rightList[i] = (int.Parse(formatted.ElementAt(formatted.Length - 1)));

            }
            return [leftList, rightList];
        }

        int[] SortListToIncreasing(int[] list){
            int[] result = list;

            int index = 0;
            while (index < result.Length){
                for (int i = index+1; i < result.Length; i++){
                    if (result[i] < result[index]){
                        int hold = result[index];
                        result[index] = result[i];
                        result[i] = hold;
                    }
                }
                index++;
            }

        return result;

        }

        int GetDistanceTo(int a, int b){
            return Math.Abs(a - b);
        }

    }
}
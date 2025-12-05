using System;
using System.Numerics;

namespace adventCal.Challenges {
    public class Day5 {

        static string data = File.ReadAllText(@"..\\..\\..\\Data\\Day5.txt");
        static string testData = "3-5\r\n10-14\r\n16-20\r\n12-18\r\n\r\n1\r\n5\r\n8\r\n11\r\n17\r\n32";


        public void One() {
            int result = 0;

            string[] rangeStrings = data.Split("\r\n\r\n")[0].Split("\r\n");
            string[] IDs = data.Split("\r\n\r\n")[1].Split("\r\n");

            List<double[]> ranges = new();

            foreach (string r in rangeStrings) {
                string[] ids = r.Split("-");

                ranges.Add([double.Parse(ids[0]), double.Parse(ids[1])]);
            }

            foreach (string s in IDs) {

                double id = double.Parse(s);

                foreach (double[] range in ranges) {
                    if (id > range[0] && id < range[1]) {
                        result++;
                        break;
                    } 
                }

                
            }

            Console.WriteLine(result);

        }

        public void Two() {
            double result = 0;

            string[] rangeStrings = data.Split("\r\n\r\n")[0].Split("\r\n");

            List<(double Start, double End)> IDs = new();

            foreach (string s in rangeStrings) {
                string[] idRanges = s.Split("-");
                IDs.Add((double.Parse(idRanges[0]), double.Parse(idRanges[1]))); // initial range
            }

            IDs.Sort((a, b) => a.Start.CompareTo(b.Start));

            // merge
            List<(double Start, double End)> merged = new();
            var current = IDs[0];

            for (int i = 1; i < IDs.Count; i++) {
                var next = IDs[i];

                if (next.Start <= current.End + 1) {
                    // they overlap or touch — expand current
                    current.End = Math.Max(current.End, next.End);
                }
                else {
                    // no overlap — push current and move on
                    merged.Add(current);
                    current = next;
                }
            }
            merged.Add(current);

            // sum
            foreach (var m in merged)
                result += m.End - m.Start + 1;

            Console.WriteLine(result);
        }
    }
}
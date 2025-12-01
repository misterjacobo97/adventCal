namespace Puzzles {
    public class Day7 {

        static StreamReader reader = new("./Data/Day7.txt");
        string Data = reader.ReadToEnd();

        struct ProductFactorPairs {
            public long product;
            public long[] factors;

            public ProductFactorPairs(int product, long[] factors){
                this.product = product;
                this.factors = factors;
            }
        }

        public void one(){
            List<ProductFactorPairs> list = new List<ProductFactorPairs>();

            // process into manageable list
            foreach(string str in Data.Trim().Split("\r\n")){
                ProductFactorPairs newPair = new ProductFactorPairs();

                string[] splitString = str.Split(':');

                // convert all string to ints
                newPair.product = long.Parse(splitString[0]);
                newPair.factors = Array.ConvertAll(splitString[1].Trim().Split(" "), c => long.Parse(c));

                list.Add(newPair);
            }

            // do the magic with the symbols...

            long sumTotal = 0;

            foreach ( ProductFactorPairs pair in list){
                bool finishedCalc = false;

                List<int> symbolSpaces = new List<int>();
                int binaryRepresentation = 0;

                // add as many symbols as there are spaces
                for (int i = 0; i < pair.factors.Length - 1; i++){
                    symbolSpaces.Add(0);
                }

                while (!finishedCalc){
                    int indexOfAggregate = -1;
                    long currentProduct = 0;

                    // reduce factors to product
                    currentProduct = pair.factors.Aggregate(0, (long acc, long x) => {
                        if (indexOfAggregate == -1){
                            acc = x;
                        }
                        else if (indexOfAggregate != -1) {
                            int currentSymbolBin = symbolSpaces[indexOfAggregate];

                            acc = GetMathAction(currentSymbolBin).Invoke(acc, x);
                        }
                        indexOfAggregate++;
                        
                        return acc;
                    });

                    // if spaces all already at 1 , finish calc
                    if (symbolSpaces.All(x => x == 1)){
                        finishedCalc = true;
                        Console.WriteLine("could not solve");
                    }

                    // if product equals the original product, finish the calc
                    else if (currentProduct == pair.product){
                        finishedCalc = true;
                        sumTotal += pair.product;
                        Console.WriteLine("solved!");

                    }

                    else {
                        // add to symbol spaces
                        binaryRepresentation += 1;
                        string binaryString = Convert.ToString(binaryRepresentation, 2);

                        for (int j = 0; j < binaryString.Length; j++){
                            symbolSpaces[j] = (int)Char.GetNumericValue(binaryString[j]);
                        }
                    }
                }
            }

            Console.WriteLine(sumTotal);
        }

        private Func<long, long, long> GetMathAction(int symbol){
            // return Mul if given a 1 or Add if a 0
            if (symbol == 0){
                return Add;
            }
            else if (symbol == 1) return Mul;

            return null;
        }

        private long Add(long a, long b){
            return a + b;
        }

        private long Mul(long a, long b){
            return a * b;
        }
    
    }
}
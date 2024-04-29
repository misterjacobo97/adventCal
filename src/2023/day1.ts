import data from "@Data/day1.txt";

const part1 = () => {
  const processedNums = data
    // breaks each line into separate string
    .split("\n")
    // gets characters out of the string
    .map((str) => {
      const arr: number[] = [];

      // Using for loop for (a-z):
      for (let i = 97; i <= 122; i++) {
        str = str.replaceAll(String.fromCharCode(i), "");
      }

      // Using for (A-Z)
      for (let i = 65; i <= 90; i++) {
        str = str.replaceAll(String.fromCharCode(i), "");
      }
      return str;
    })
    // take away middle numbers and covert to number
    .map((arr) => +(arr[0] + arr[arr.length - 1]));

  // sum all the nums up
  const sum = processedNums.reduce((p, c) => p + c);

  return sum;
};

const part2 = () => {
  const nums = [
    ["one", 1],
    ["two", 2],
    ["three", 3],
    ["four", 4],
    ["five", 5],
    ["six", 6],
    ["seven", 7],
    ["eight", 8],
    ["nine", 9],
  ];

  const lines = data.split("\n");

  // thwe result
  let sum = 0;

  // for each line
  const formattedLines = lines.map((line) => {
    let numArr: string = line;

    // replace words to nums
    nums.map((tuple) => {
      numArr = numArr.replaceAll(
        tuple[0].toString(),
        tuple[0].toString()[0] +
          tuple[1].toString() +
          tuple[0].toString()[tuple[0].toString().length - 1],
      );
    });

    // take away the letters
    let newArr: string = "";
    for (const l of numArr) {
      !Number.isNaN(+l) && (newArr += l);
    }
    // numArr = newArr

    // make into 2 digit
    let newNum = newArr[0] + newArr[newArr.length - 1];

    console.log(line + ": " + +newNum);
    sum += +newNum;
    // return +newNum
  });

  console.log(sum);

  // console.log(formattedLines.reduce((p,n) =>  n + p))
};
part2();

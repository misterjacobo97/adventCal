import data from "@Data/day3.txt";
import { watch } from "fs";

const nums = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];

function sortedData() {
  // separates each line
  const cleanData = data
    .trim()
    .split("\n")

    .map((l) => {
      const arr: string[] = ["."];

      for (const char of l) {
        arr.push(char);
      }

      arr.push(".");

      return arr;
    });

  return cleanData;
}

const part1 = () => {
  const arr = sortedData();

  // extra line at start and end of array
  const dotLines = () => {
    const dotArr = [];
    for (let i = 0; i < arr.length; i++) {
      dotArr.push(".");
    }
    return dotArr;
  };

  arr.unshift(dotLines());
  arr.push(dotLines());

  const dataStartLine = 1;
  const dataEndLine = arr.length - 2;

  // store numbers and symbols and their index
  const numMatchIndexes = [];
  const symbolMatchIndexes = [];

  for (let row = 0; row < arr.length; row++) {
    let col = 0;

    for (const char of arr[row]) {
      if (nums.includes(char)) {
        numMatchIndexes.push({
          row: row,
          col: col,
          char: char,
          engPart: false,
        });
      } else if (char !== ".") {
        symbolMatchIndexes.push({ row: row, col: col, char: char });
      }
      col = col + 1;
    }
  }

  // check if engPart
  for (const num of numMatchIndexes) {
    for (const sym of symbolMatchIndexes) {
      if (sym.row >= num.row - 1 && sym.row <= num.row + 1) {
        if (sym.col >= num.col - 1 && sym.col <= num.col + 1) {
          num.engPart = true;
        }
      }
    }
  }

  const checkedNums = [];

  let formedNum = { engPart: false, char: "" };

  for (let i = 0; i < numMatchIndexes.length; i++) {
    if (formedNum.char === "") {
      formedNum.char += numMatchIndexes[i].char;
    }
    if (i > 0 && formedNum.char !== "") {
      if (
        numMatchIndexes[i - 1].row === numMatchIndexes[i].row &&
        numMatchIndexes[i].col - 1 - numMatchIndexes[i - 1].col === 1
      ) {
        formedNum.char += numMatchIndexes[i].char;
      } else if (numMatchIndexes[i - 1].col !== numMatchIndexes[i].col - 1) {
        checkedNums.push(formedNum);
        formedNum.char = numMatchIndexes[i].char;

        formedNum.engPart = numMatchIndexes[i].engPart;
      }
    }
    if (numMatchIndexes[i].engPart === true) {
    }
  }

  console.log(checkedNums);

  return "";
};

part1();

// const part1 = () => {
//   const data = sortedData();
//
//   let sum = 0;
//
//   data.nums.forEach((num) => {
//     //console.log(data.data[num.line]?.slice(num.places[0], num.places[1]));
//
//     const linesToCheck: number[] = [];
//
//     // which lines to check for symbols in
//     linesToCheck.push(num.line);
//
//     if (num.line > 0) {
//       linesToCheck.push(num.line - 1);
//     }
//     if (num.line < sortedData().data.length - 1) {
//       linesToCheck.push(num.line + 1);
//     }
//
//     // checks for symbol around the num
//     for (
//       let i = linesToCheck[0];
//       i <= linesToCheck[linesToCheck.length - 1];
//       i++
//     ) {
//       if (
//         data.symbols
//           .find((line) => line.line === i)
//           ?.symbols.some(
//             (symInd) =>
//               symInd >
//                 (num.places[0] === 0 ? num.places[0] : num.places[0] - 1) &&
//               symInd <
//                 (num.places[1] === data.data[0]!.length - 1
//                   ? num.places[1]
//                   : num.places[1] + 1),
//           )
//       ) {
//         // console.log(
//         //   "at line: ",
//         //   num.line,
//         //   " number: ",
//         //   data.data[num.line]!.slice(num.places[0], num.places[1]),
//         // );
//         sum += num.number;
//       }
//     }
//   });
//   data.nums.map((arr) => console.log(arr.number));
//   console.log(sum);
//   //console.log(sortedData().symbols);
// };

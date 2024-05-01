import data from "@Data/day3.txt";

function sortedData() {
  return data.split("\n").map((line) => line.split(/^[\^\.]+$/));
}

const part1 = () => {
  console.log(sortedData());
};

part1();

import data from "@Data/day2.txt";

const processedGames = data
  // splits each line into its own string
  .split("\n")
  // separates the game num from the colours
  .map((game) => {
    const gameNum = game.slice(game.indexOf("Game"), game.indexOf(":"));
    // replaces all , endings with ; to standardise
    let sortedObject = {
      game: +gameNum.replace("Game ", ""),
      arr: game
        .slice(game.indexOf(":") + 1)
        .replaceAll(",", ";")
        .split(";")
        // trim any whitespace
        .map((str) => str.trim())
        .map((str) => {
          // separe into color and number -> convert number to number not string
          const newStr = str.split(" ");

          return [+newStr[0], newStr[1]] as [number, "red" | "green" | "blue"];
        }),
    };

    return sortedObject;
  });

const part1 = () => {
  const possibilityChecked = processedGames.map((sortedObject) => {
    const cubeLimits = {
      red: 12,
      green: 13,
      blue: 14,
    };

    let possible = true;
    // check if game was possible using the limits
    sortedObject.arr.forEach((color) => {
      console.log(
        cubeLimits[color[1]] < color[0]
          ? color[1] + ": " + color[0]
          : "its fine",
      );
      if (cubeLimits[color[1]] < +color[0] && possible !== false) {
        possible = false;
      }
    });

    return { game: sortedObject.game, possible: possible };
  });
  let totalID = 0;
  // add the ID of possible games to the total
  possibilityChecked
    .filter((game) => game.possible === true)
    .forEach((game) => (totalID += game.game));

  console.log(totalID);
  return totalID;
};

const part2 = () => {
  return (
    processedGames
      .map((game) => {
        const cubeMin = {
          red: 0,
          green: 0,
          blue: 0,
        };
        // check the lowest possible number each colour
        game.arr.map((col) => {
          if (cubeMin[col[1]] < col[0]) {
            cubeMin[col[1]] = col[0];
          }
        });
        // then multiply the lowest possible amount with each other
        return cubeMin.red * cubeMin.green * cubeMin.blue;
      })
      // and then add all the products together
      .reduce((p, c) => (p += c))
  );
};

console.log(part2());

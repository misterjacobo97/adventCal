import data from "@Data/day2.txt";

const part1 = () => {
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

            return [+newStr[0], newStr[1]] as [
              number,
              "red" | "green" | "blue",
            ];
          }),
      };

      const cubeLimits = {
        red: 12,
        green: 13,
        blue: 14,
      };

      let possible = true;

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
  processedGames
    .filter((game) => game.possible === true)
    .forEach((game) => (totalID += game.game));

  console.log(totalID);
};

part1();

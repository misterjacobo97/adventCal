import data from '../data/2023/day1.txt'

const part2 = () => {
    const nums = [
        ['one', 1],
        ['two', 2],
        ['three', 3],
        ['four', 4],
        ['five', 5],
        ['six', 6],
        ['seven', 7],
        ['eight', 8],
        ['nine', 9],
    ]

    const lines = data.split('\n')

    // thwe result
    let sum = 0

    // for each line
    const formattedLines = lines.map(line => {
        let numArr : string = line

        // replace words to nums
        nums.map(tuple => {
            numArr = numArr.replaceAll(tuple[0].toString(),tuple[0].toString()[0] + tuple[1].toString() + tuple[0].toString()[tuple[0].toString().length - 1])
        }) 


        // take away the letters
        let newArr : string = ''
        for (const l of numArr){
            !Number.isNaN(+l) && (newArr += l)
        }
        // numArr = newArr

        // make into 2 digit
        let newNum = newArr[0] + newArr[newArr.length - 1]

        console.log(line + ': ' + (+newNum))
        sum += +newNum
        // return +newNum
    })

    console.log(sum)

    // console.log(formattedLines.reduce((p,n) =>  n + p))
}
part2()
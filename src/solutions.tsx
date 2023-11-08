import axios from 'axios';
// import file from './data/dataDay1.txt'

const DayOne = async() => {
	const file = await Bun.file('./src/data/dataDay1.txt').text()

	// console.log(file)
	const calsArrays = file.toString().split('\n\n').map((nums) => nums.split('\n'));

	const totalPerElf = calsArrays.map((calGroup) => {
		let sum : number = 0;

		calGroup.map(cals => sum += +cals as number)

		return sum
	})

	const sortedElfs = () => {
		return totalPerElf.sort((a,b) => b - a)
	}

	const greedyElf = sortedElfs()[0]

	console.log(greedyElf)
	return greedyElf
}

const DayTwo = async() => {
	const file = await Bun.file('./src/data/dataDay2.txt').text()

	const pairsArr = file.split('\r\n').map(pair => pair.split(' '))

	const scoreArr = pairsArr.map(game => {
		const played = (choice : string) : number => {
			if(choice == "A" || choice == "X"){return 1}
			if(choice == "B" || choice == "Y"){return 2}
			return 3
		}

		const results = (pair : number[]) => {
			// draw score
			if (pair[0] == pair[1]){return pair[1] + 3}
			// win score
			if (
				// paper vs scissors
				(pair[0] == 2 && pair[1] == 3) ||
				// rock vs scissors
				(pair[0] == 3 && pair[1] == 1) ||
				// scissors vs paper
				(pair[0] == 1 && pair[1] == 2)
			){return pair[1] + 6}
			// lose score
			return pair[1] + 0
		} 

		return results([played(game[0]), played(game[1])])
	})

	const finalScore = () => {
		let final = 0;
		scoreArr.map(score => final += score)

		return final
	}
	console.log(finalScore())
	return finalScore()
}

const DayThree = async() => {
	const file = await Bun.file('./src/data/dataDay3.txt').text()

	const rucksacks = file.split('\r\n').map(bothComps => {
		// separates into two equal length halfs
		return [bothComps.slice(0, (bothComps.length ) / 2),bothComps.slice((bothComps.length) / 2, bothComps.length )]
	})

	function letterCode(letter : string){
		if(letter === letter.toLocaleLowerCase()){return letter.charCodeAt(0) - 96}
		return letter.charCodeAt(0) - 38
	};

	const priorities = rucksacks.map(sack => {
		for (const letter of sack[0]){
			for (const compare of sack[1]){
				
				if (letter === compare){
					return letterCode(letter)

				} 
			}
		}
	})

	const total = () => {
		let total = 0;

		priorities.map(n => (n)? total += n : 0)

		return total
	}
	console.log(total())

}

const DayFour = async() => {
	const file = await Bun.file('./src/data/dataDay4.txt').text()

	const sectionPairs = file.split('\r\n').map(sections => { return sections.split(',')})

	
	console.log(sectionPairs)
}

DayFour()
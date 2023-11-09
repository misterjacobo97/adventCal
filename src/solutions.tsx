import axios from 'axios';
// import file from './data/dataDay1.txt'

const DayOne = async(part: number = 1) => {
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

	if (part === 1){
		
		console.log( sortedElfs()[0])
		return sortedElfs()[0]
	}
	else if (part === 2){
		
		const topThree = sortedElfs().slice(0,3).reduce((cal, total) => total + cal)

		console.log( topThree)
		return topThree
	}

}

const DayTwo = async(part: number = 1) => {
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

const DayThree = async(part: number = 1) => {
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

const DayFour = async(part: number = 1) => {
	const file = await Bun.file('./src/data/dataDay4.txt').text()

	// seapare the pair into arrays
	const sectionPairs = file.split('\r\n').map(sections => { return sections.split(',')})

	// convert all the numbers in the ranges
	const converted = sectionPairs.map(ranges => {
		const elf1 = ranges[0].split('-').map(rangeEnd => +rangeEnd);
		const elf2 = ranges[1].split('-').map(rangeEnd => +rangeEnd);

		return [elf1, elf2]
	})

	let overlaps = 0;

	if (part === 1){		
		// check if one range in inside the other range
		converted.map(pairs => {
			const elf1 = pairs[0]
			const elf2 = pairs[1]
	
			if(elf1[0] >= elf2[0] && elf1[1] <= elf2[1]){overlaps += 1; console.log(elf1, ' in ', elf2)}
			else if(elf2[0] >= elf1[0] && elf2[1] <= elf1[1]){overlaps += 1; console.log(elf2, ' in ', elf1)}
		})

	}
	if (part === 2){
		// check if one range overlaps the other
		converted.map(pairs => {
			const elf1 = pairs[0]
			const elf2 = pairs[1]
	
			if(elf1[0] >= elf2[0] && elf1[0] <= elf2[1]){overlaps += 1; console.log(elf1, ' overlaps ', elf2)}
			else if(elf2[0] >= elf1[0] && elf2[0] <= elf1[1]){overlaps += 1; console.log(elf2, ' overlaps ', elf1)}
		})
	}

	console.log(overlaps)
	return overlaps
	


}

DayOne(2)
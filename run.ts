import { existsSync, readFileSync } from 'fs'
import { List } from './common'

type Answer = number | string
type Day = (rows: string[]) => [Answer, Answer?]

const readDayRows = (year: number, day: number) =>
  readFileSync(`./${year}/input/day${day}.txt`, 'utf8').trimEnd().split('\n')

/**
 * Expected answers from `<year>/input/answers.txt`, where each line is `<day>: <part1> [<part2>]`,
 * with `-` as a placeholder for an unknown answer. A multi-line answer is instead stored in
 * `<year>/input/day<day>-answer<part>.txt`.
 */
const readAnswers = (year: number, day: number): (string | undefined)[] => {
  const path = `./${year}/input/answers.txt`
  const line = existsSync(path)
    ? readFileSync(path, 'utf8')
        .split('\n')
        .find(line => line.split(':')[0].trim() === `${day}`)
    : undefined
  const answers =
    line
      ?.slice(line.indexOf(':') + 1)
      .trim()
      .split(/ +/) ?? []

  return [1, 2].map(part => {
    const answer = answers[part - 1]
    const partPath = `./${year}/input/day${day}-answer${part}.txt`

    if (answer && answer !== '-') {
      return answer
    }

    return existsSync(partPath) ? readFileSync(partPath, 'utf8') : undefined
  })
}

const getCode = async (year: number, day: number): Promise<Day> =>
  (await import(`./${year}/day${day}`)).default

const trimNewlines = (text: string) => text.replace(/^\n+|\n+$/g, '')

const printResult = (
  part: number,
  result: Answer | undefined,
  expected: string | undefined,
) => {
  console.log(result)

  const actual = result === undefined ? '' : String(result)

  if (expected === undefined) {
    if (actual !== '') {
      console.error(`No answer recorded for part ${part}.`)
    }
  } else if (trimNewlines(actual) !== trimNewlines(expected)) {
    console.error(`Expected ${expected} in part ${part}, got ${actual}!`)
  }
}

const runDay = async (
  day = new Date().getDate(),
  year = new Date().getFullYear(),
) => {
  const input = readDayRows(year, day)
  const code = await getCode(year, day)
  const [expected1, expected2] = readAnswers(year, day)

  const [result1, result2] = code(input)

  printResult(1, result1, expected1)
  printResult(2, result2, expected2)
}

const runYear = async (year = new Date().getFullYear()) => {
  const maxDay = year === new Date().getFullYear() ? new Date().getDate() : 25

  const yearStart = Date.now()

  for (const day of List.range(1, maxDay + 1)) {
    console.log('----------------------------------------')
    console.log(`${year}: Day ${day}`)
    const start = Date.now()

    try {
      await runDay(day, year)
    } catch (error) {
      console.error((error as Error).message)
    }

    const end = Date.now()
    console.log(`Time: ${(end - start) / 1000} s`)
  }

  const yearEnd = Date.now()
  console.log('----------------------------------------')
  console.log(`Total time: ${(yearEnd - yearStart) / 1000} s`)
  console.log('----------------------------------------')
}

const run = async (mode: string, ...calendar: string[]) => {
  const now = new Date()

  if (mode === 'day') {
    const [day, year] = calendar
    await runDay(
      day ? parseInt(day) : now.getDate(),
      year ? parseInt(year) : now.getFullYear(),
    )
  } else if (mode === 'year') {
    const [year] = calendar
    await runYear(year ? parseInt(year) : now.getFullYear())
  }
}

const [, , mode, ...calendar] = process.argv

run(mode, ...calendar).catch(console.error)

module DayUtils

open System
open System.IO

let private inputDir (year: int) =
    Path.Combine(__SOURCE_DIRECTORY__, "..", string year, "input")

let private inputPath (year: int, day: int) =
    Path.Combine(inputDir year, $"day{day}.txt")

let readInput = inputPath >> File.ReadAllLines

/// Expected answers from `<year>/input/answers.txt`, where each line is `<day>: <part1> [<part2>]`,
/// with `-` as a placeholder for an unknown answer. A multi-line answer is instead stored in
/// `<year>/input/day<day>-answer<part>.txt`. Missing answers are `None`.
let readAnswers (year: int, day: int) =
    let path = Path.Combine(inputDir year, "answers.txt")

    let parseLine (line: string) =
        match line.Split(':', 2) with
        | [| d; answers |] when d.Trim() = string day ->
            Some(answers.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        | _ -> None

    let answers =
        if File.Exists path then
            File.ReadAllLines path |> Array.tryPick parseLine |> Option.defaultValue [||]
        else
            [||]

    let readPart part =
        let partPath = Path.Combine(inputDir year, $"day{day}-answer{part}.txt")

        match Array.tryItem (part - 1) answers with
        | Some answer when answer <> "-" -> Some answer
        | _ when File.Exists partPath -> Some(File.ReadAllText partPath)
        | _ -> None

    readPart 1, readPart 2

let extractParams () =
    let args = Environment.GetCommandLineArgs()

    let parts = args[1].Split "/"
    let fileName = Array.last parts
    let dir = parts.[Array.length parts - 2]

    let year = dir[0..3] |> int

    let day = (fileName.Split(".").[0])[3..] |> int

    year, day

let private timed f =
    let stopwatch = Diagnostics.Stopwatch.StartNew()
    let result = f ()
    stopwatch.Stop()
    result, stopwatch.ElapsedMilliseconds

let private printElapsed = printfn "Elapsed Time: %d milliseconds"

let private checkPart part expected result =
    printfn "%A" result

    let actual = string result

    match expected with
    | Some(expected: string) ->
        if expected.Trim '\n' <> actual.Trim '\n' then
            printfn "Expected %s in part %d, got %s!" expected part actual
    | None ->
        if actual <> "" then
            printfn "No answer recorded for part %d." part

/// Used from 2024 onwards, run through `Program.fs`.
let solveDay (solve: array<string> -> 'A1 * 'A2) date =
    if File.Exists(inputPath date) then
        let input = readInput date
        let expected1, expected2 = readAnswers date

        let (result1, result2), elapsed = timed (fun () -> solve input)

        checkPart 1 expected1 result1
        checkPart 2 expected2 result2
        printElapsed elapsed
    else
        let year, day = date
        printfn "No input for %d day %d." year day

/// Used by the standalone scripts before 2024, which infer the date from the script path.
let runDay (solve: array<string> -> 'A1 * 'A2) = extractParams () |> solveDay solve

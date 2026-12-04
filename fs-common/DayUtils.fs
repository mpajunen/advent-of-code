module DayUtils

open System
open System.IO

let private inputDir (year: int) =
    Path.Combine(__SOURCE_DIRECTORY__, "..", string year, "input")

let readInput (year: int, day: int) =
    Path.Combine(inputDir year, $"day{day}.txt") |> File.ReadAllLines

/// Expected answers from `<year>/input/answers.txt`, where each line is `<day>: <part1> [<part2>]`.
/// Empty if none are recorded for the day.
let readAnswers (year: int, day: int) =
    let path = Path.Combine(inputDir year, "answers.txt")

    let parseLine (line: string) =
        match line.Split(':', 2) with
        | [| d; answers |] when d.Trim() = string day ->
            Some(answers.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        | _ -> None

    if File.Exists path then
        File.ReadAllLines path |> Array.tryPick parseLine |> Option.defaultValue [||]
    else
        [||]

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

let private checkPart part (answers: string array) result =
    printfn "%A" result

    let actual = string result

    match Array.tryItem (part - 1) answers with
    | Some expected when expected <> "" ->
        if expected <> actual then
            printfn "Expected %s in part %d, got %s!" expected part actual
    | _ ->
        if actual <> "" then
            printfn "No answer recorded for part %d." part

/// Used from 2024 onwards: results are checked against `<year>/input/answers.txt`.
let solveDay (solve: array<string> -> 'A1 * 'A2) date =
    let input = readInput date
    let answers = readAnswers date

    let (result1, result2), elapsed = timed (fun () -> solve input)

    checkPart 1 answers result1
    checkPart 2 answers result2
    printElapsed elapsed

/// Legacy scripts (before 2024) return their expected values alongside the results.
type SolveDay<'A1, 'A2> = array<string> -> 'A1 * 'A2 * 'A1 * 'A2

let runDay (solve: SolveDay<_, _>) =
    let input = extractParams () |> readInput

    let (result1, result2, expected1, expected2), elapsed = timed (fun () -> solve input)

    printfn "%A" result1

    if result1 <> expected1 then
        printfn "Expected %A in part 1, got %A!" expected1 result1

    printfn "%A" result2

    if result2 <> expected2 then
        printfn "Expected %A in part 2, got %A!" expected2 result2

    printElapsed elapsed

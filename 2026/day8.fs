module Year2026.Day8

let parseInput (input: string array) =
    match input |> Array.map (fun line -> line.Split " " |> Array.last) with
    | [| seed; start; length |] -> seed, int64 start, int64 length
    | _ -> failwith "Unexpected input"

let combineStr = Seq.map string >> String.concat ""

let previousIndex offset n =
    // abcde a cb edc caed ebcae cdebca

    //                   1 11111 111122
    //       1 23 456 7890 12345 678901
    let addedAs = n - offset + 1L

    // n = G * (G + 1) / 2  =>   G = (-1 + sqrt(1 + 8 * n)) / 2

    //       1 22 333 4444 55555 666666
    let group = (-1.0 + sqrt (1.0 + 8.0 * float addedAs)) / 2.0 |> ceil |> int64

    //                     11111 111111
    //       0 11 333 6666 00000 555555
    let groupFirst = group * (group - 1L) / 2L

    //       0 01 012 0123 01234 012345
    let groupIndex = addedAs - groupFirst - 1L

    //                           1
    //       0 21 432 6543 87654 098765
    (group - 1L) * 2L - groupIndex

let solvePassword (seed: string) start length =
    let offset = seed.Length |> int64

    let rec getNth =
        function
        | n when n < offset -> seed[int n]
        | n -> n |> previousIndex offset |> getNth

    [ start - 1L .. start + length - 2L ] |> List.map getNth |> combineStr

let solve (input: string array) =
    let seed, start, length = parseInput input

    solvePassword seed start length, solvePassword seed (start + 100_000_000_000_000L) length

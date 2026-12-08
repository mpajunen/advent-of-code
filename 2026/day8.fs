module Year2026.Day8

let parseInput (input: string array) =
    match input |> Array.map (fun line -> line.Split " " |> Array.last) with
    | [| seed; start; length |] -> seed, int64 start, int64 length
    | _ -> failwith "Unexpected input"

let combineStr = Seq.map string >> String.concat ""

let solvePassword (seed: string) start length =
    let offset = seed.Length |> int64

    let getPreviousIndex n =
        // abcde a cb edc caed ebcae cdebca
        //                   1 11111 111122
        //       1 23 456 7890 12345 678901
        let addedAs = n - offset + 1L

        //       1 22 333 4444 55555 666666
        let group = (-1.0 + sqrt (1.0 + 8.0 * float addedAs)) / 2.0 |> ceil |> int64
        //                1111 11111 222222
        //       1 33 666 0000 55555 111111
        let groupLast = group * (group + 1L) / 2L

        //       0 01 012 0123 01234 012345
        let groupIndex = group - groupLast + addedAs - 1L

        //                           1
        //       0 21 432 6543 87654 098765
        (group - 1L) * 2L - groupIndex

    let rec getNth =
        function
        | n when n < offset -> seed[n |> int]
        | n -> n |> getPreviousIndex |> getNth

    [ start - 1L .. start + length - 2L ] |> List.map getNth |> combineStr

let solve (input: string array) =
    let seed, start, length = parseInput input

    solvePassword seed start length, solvePassword seed (start + 100_000_000_000_000L) length

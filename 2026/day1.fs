module Year2026.Day1

let mostCommon = Array.countBy id >> Array.sortByDescending snd >> Array.map fst

let solve =
    DayUtils.solveDay (fun input ->
        let common = input |> Array.map int |> mostCommon

        let result1 = common[0..2] |> Array.reduce (*)
        let result2 = common[^2..] |> Array.reduce (*)

        result1, result2, 281965740, 143638748)

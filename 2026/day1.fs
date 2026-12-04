module Year2026.Day1

let mostCommon = Array.countBy id >> Array.sortByDescending snd >> Array.map fst

let solve (input: string array) =
    let common = input |> Array.map int |> mostCommon

    common[0..2] |> Array.reduce (*), common[^2..] |> Array.reduce (*)

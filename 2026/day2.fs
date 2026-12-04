module Year2026.Day2

let wps = "roygbv" |> Seq.indexed |> Seq.map (fun (i, c) -> c, i) |> Map


let diff source target =
    Map.find target wps - Map.find source wps

let distance source target =
    (diff source target + Map.count wps - 1) % Map.count wps + 1

let rec travel current =
    function
    | [] -> 0
    | next :: rest -> distance current next + travel next rest

let rec travelLong current =
    function
    | [] -> 0
    | counts ->
        let next, count = counts |> List.maxBy (fst >> distance current)
        let remaining = counts |> List.filter (fst >> (<>) next)

        distance current next + (count - 1) * Map.count wps + travelLong next remaining

let solve =
    DayUtils.solveDay (fun input ->
        let result1 = input[0] |> Seq.toList |> travel 'r'
        let result2 = input[0] |> Seq.toList |> List.countBy id |> travelLong 'r'

        result1, result2, 3411, 5623)

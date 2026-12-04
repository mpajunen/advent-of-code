module Year2026.Day2

let colors = "roygbv"

let distance (source: char) (target: char) =
    (colors.IndexOf target - colors.IndexOf source + colors.Length - 1) % colors.Length
    + 1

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

        distance current next + (count - 1) * colors.Length + travelLong next remaining

let solve (input: string array) =
    input[0] |> Seq.toList |> travel 'r', input[0] |> Seq.toList |> List.countBy id |> travelLong 'r'

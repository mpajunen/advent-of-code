module Year2026.Day5

let parseOperation =
    function
    | Input.ParseRegex "\[(\d+)\]" [ value ] -> fun n -> n * 10 + int value
    | Input.ParseRegex "\[\*(\d+)\]" [ value ] -> fun n -> n * int value
    | Input.ParseRegex "\[\/(\d+)\]" [ value ] -> fun n -> n / int value
    | Input.ParseRegex "\[(\d+)->(\d+)\]" [ a; b ] -> fun n -> n.ToString().Replace(char a, char b) |> int
    | Input.ParseRegex "\[oct\]" [] -> fun n -> System.Convert.ToInt32(System.Convert.ToString(n, 8))
    | Input.ParseRegex "\[bksp\]" [] -> fun n -> n / 10
    | s -> failwithf "Unknown input: %s" s

let press op value =
    match op value with
    | newValue when newValue < 10_000 -> newValue
    | _ -> value

let pressAll maxPresses ops =
    let mutable results = Set.empty

    let rec pressAllOnce presses values =
        let newVals =
            ops
            |> Array.collect (fun op -> Array.map (press op) values)
            |> Array.distinct
            |> Array.filter (fun n -> not (Set.contains n results))

        if not <| Array.isEmpty newVals then
            results <- Set.union results (Set newVals)

            match maxPresses with
            | Some max when presses >= max -> ()
            | _ -> pressAllOnce (presses + 1) newVals

    pressAllOnce 1 [| 0 |]

    results

let solve (input: string array) =
    let operations = input[0].Split ' ' |> Array.map parseOperation

    operations |> pressAll (Some 3) |> Seq.sum, operations |> pressAll None |> Seq.sum

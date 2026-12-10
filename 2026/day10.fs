module Year2026.Day10

open Vec2

let isAccessible region =
    Grid.tryGet region >> Option.exists ((<>) '#')

let regionSteps region =
    let rec stepsToShelter covered frontier =
        let next =
            frontier
            |> List.collect Move.adjacent
            |> List.filter (isAccessible region)
            |> List.filter (fun p -> not (List.contains p covered))

        match next |> List.exists (Grid.get region >> (=) 'S') with
        | true -> 1
        | false -> 1 + stepsToShelter (covered @ next) next

    region
    |> Grid.findKeys ((=) '@')
    |> Seq.sumBy (fun robot -> stepsToShelter [ robot ] [ robot ])

let solve (input: string array) =
    let regions = input |> Collection.splitOn ((=) "") |> Array.map Grid.fromRows

    regions |> Array.map (regionSteps >> int64) |> Array.reduce (*), 0

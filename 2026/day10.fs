module Year2026.Day10

open Vec2

type SubRegion = { Costs: Map<Vec, int>; Start: Vec }

type Region = SubRegion list

let isAccessible region =
    Grid.tryGet region >> Option.exists ((<>) '#')

let buildSubRegion map shelter =
    let costs = Grid.distanceMap (isAccessible map) shelter

    let robot =
        Grid.findKeys ((=) '@') map |> Seq.find (fun p -> Map.containsKey p costs)

    { Costs = costs; Start = robot }

let buildRegion map =
    Grid.findKeys ((=) 'S') map |> Seq.map (buildSubRegion map) |> Seq.toList

let directRegionLength = List.sumBy (fun s -> s.Costs |> Map.find s.Start)

let solve (input: string array) =
    let regions =
        input |> Collection.splitOn ((=) "") |> Array.map (Grid.fromRows >> buildRegion)

    regions |> Array.map (directRegionLength >> int64) |> Array.reduce (*), 0

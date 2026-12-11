module Year2026.Day10

open System.Collections.Generic

open Vec2

type SubRegion =
    { Distances: Map<Vec, int>
      Position: Vec }

let isAccessible region =
    Grid.tryGet region >> Option.exists ((<>) '#')

let buildSubRegion map shelter =
    let costs = Grid.distanceMap (isAccessible map) shelter

    let robot =
        Grid.findKeys ((=) '@') map |> Seq.find (fun p -> Map.containsKey p costs)

    { Distances = costs; Position = robot }

let buildRegion map =
    Grid.findKeys ((=) 'S') map |> Seq.map (buildSubRegion map) |> Seq.toList

let toShelter sr = sr.Distances |> Map.find sr.Position

type State =
    { SubRegions: SubRegion list
      Steps: int }

let priority s =
    s.Steps + (s.SubRegions |> List.map toShelter |> List.max)

let broadCastRegionLength subRegions =
    let frontier = PriorityQueue()
    let enqueue s = frontier.Enqueue(s, priority s)

    let costs = Dictionary()

    let previousCost robots =
        match costs.TryGetValue robots with
        | false, _ -> System.Int32.MaxValue
        | true, n -> n

    let stepSubRegion (dir: Dir) sr =
        let position = sr.Position + dir

        if Map.containsKey position sr.Distances then
            { sr with Position = position }
        else
            sr

    let stepRegion s dir =
        { SubRegions = s.SubRegions |> List.map (stepSubRegion dir)
          Steps = s.Steps + 1 }

    let nextSteps s = Dir.all |> List.map (stepRegion s)

    let isFinal = _.SubRegions >> List.forall (toShelter >> (=) 0)

    let rec findFinalCost () =
        match frontier.Dequeue() with
        | state when isFinal state -> state.Steps
        | state ->
            for next in nextSteps state do
                let robots = next.SubRegions |> List.map _.Position

                if next.Steps < previousCost robots then
                    costs[robots] <- next.Steps
                    enqueue next

            findFinalCost ()

    enqueue { SubRegions = subRegions; Steps = 0 }

    findFinalCost ()

let instructionTotal regionLength =
    Array.map (regionLength >> int64) >> Array.reduce (*)

let solve (input: string array) =
    let regions =
        input |> Collection.splitOn ((=) "") |> Array.map (Grid.fromRows >> buildRegion)

    regions |> instructionTotal (List.sumBy toShelter), regions |> instructionTotal broadCastRegionLength

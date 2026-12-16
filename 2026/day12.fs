module Year2026.Day12

open Vec2

type Room =
    { Name: char
      Recursive: Grid<char>
      Mundane: Grid<char>
      Size: int }

type Entrance = { Side: Dir; SideIndex: int64 }
type Target = { Entrance: Entrance; Distance: int64 }
type SideRoutes = Map<int64, Target list>
type RoomRoutes = Map<Dir, SideRoutes>
type LevelRoutes = Map<char, RoomRoutes>

let parseRoom (rowGroups: string array array) =
    { Name = rowGroups[0].[0].[6]
      Recursive = Grid.fromRows rowGroups[1]
      Mundane = Grid.fromRows rowGroups[2]
      Size = rowGroups[1].Length }

let parseInput =
    Collection.splitOn ((=) "") >> Array.chunkBySize 4 >> Array.map parseRoom

module MundaneMap =
    let entrancePosition size =
        function
        | Dir.Left -> { X = 0; Y = size / 2 }
        | Dir.Right -> { X = size - 1; Y = size / 2 }
        | Dir.Up -> { X = size / 2; Y = 0 }
        | Dir.Down -> { X = size / 2; Y = size - 1 }

    let entranceTargets room sourceDir : Target list =
        let distanceMap =
            entrancePosition room.Size sourceDir
            |> Grid.distanceMap (Grid.tryGet room.Mundane >> Option.exists ((=) '.'))

        Dir.all
        |> List.filter ((<>) sourceDir)
        |> List.choose (fun targetDir ->
            let entrance = entrancePosition room.Size targetDir

            Map.tryFind entrance distanceMap
            |> Option.map (fun distance ->
                { Entrance = { Side = targetDir; SideIndex = 0 }
                  Distance = distance }))

    let roomRoutes room : RoomRoutes =
        Dir.all
        |> List.map (fun source -> source, Map [ 0L, entranceTargets room source ])
        |> Map

    let routes = Map.map (fun _ room -> roomRoutes room)

module RecursiveMap =
    type SearchState =
        { Position: Vec
          From: Dir
          SubIndex: int64
          Distance: int64 }

    let sidePosition size index =
        function
        | Dir.Left -> { X = 0; Y = index }
        | Dir.Right -> { X = size - 1; Y = index }
        | Dir.Up -> { X = index; Y = 0 }
        | Dir.Down -> { X = index; Y = size - 1 }

    let positionIndex p =
        function
        | Dir.Left -> p.Y
        | Dir.Right -> p.Y
        | Dir.Up -> p.X
        | Dir.Down -> p.X

    let cornerIndex size level cellIndex =
        int64 cellIndex * pown (int64 size) (level - 1)

    let sideIndex size level cellIndex subIndex =
        cornerIndex size level cellIndex + int64 subIndex

    let startState size side cellIndex subIndex =
        { Position = sidePosition size cellIndex side
          From = side
          SubIndex = subIndex
          Distance = 0L }

    let traverse state route =
        { Position = state.Position + route.Entrance.Side
          From = Dir.opposite route.Entrance.Side
          SubIndex = state.SubIndex
          Distance = state.Distance + route.Distance + 1L }

    let newRoute size level state route =
        { Entrance =
            { Side = route.Entrance.Side
              SideIndex = sideIndex size level (positionIndex state.Position route.Entrance.Side) state.SubIndex }
          Distance = state.Distance + route.Distance }

    let roomRoutes level (subRoutes: LevelRoutes) room : RoomRoutes =
        let rec explore state =
            let roomName = Grid.get room.Recursive state.Position

            subRoutes[roomName][state.From]
            |> Map.tryFind state.SubIndex
            |> Option.defaultValue []
            |> List.collect (fun route ->
                // Loop detection not needed due to map structure
                match traverse state route with
                | newState when Grid.isWithin room.Recursive newState.Position -> explore newState
                | _ -> [ newRoute room.Size level state route ])

        let buildCell side cellIndex =
            let buildEntry = startState room.Size side cellIndex >> explore

            let cellRoom = sidePosition room.Size cellIndex side |> Grid.get room.Recursive

            subRoutes[cellRoom][side]
            |> Map.keys
            |> Seq.map (fun subIndex -> sideIndex room.Size level cellIndex subIndex, buildEntry subIndex)
            |> Seq.filter (fun (_, entryRoutes) -> entryRoutes <> [])

        let buildSide side : SideRoutes =
            [ 0 .. room.Size - 1 ] |> Seq.collect (buildCell side) |> Map

        Dir.all |> List.map (fun side -> side, buildSide side) |> Map

    let levelRoutes roomMap level subRoutes =
        roomMap |> Map.map (fun _ room -> roomRoutes level subRoutes room)

let rec findRoutes roomMap =
    function
    | 0 -> roomMap |> MundaneMap.routes
    | level -> findRoutes roomMap (level - 1) |> RecursiveMap.levelRoutes roomMap level

let solve (input: string array) =
    let roomMap = input |> parseInput |> Array.map (fun room -> room.Name, room) |> Map

    let routes = findRoutes roomMap (1 + 8)

    let distances =
        Map.find Dir.Left routes['T'] |> Map.values |> Seq.collect (Seq.map _.Distance)

    distances |> Seq.min, ()

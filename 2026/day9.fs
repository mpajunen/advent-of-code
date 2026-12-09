module Year2026.Day9

open Vec2

type Path =
    { Positions: Vec list
      End1: Vec
      End2: Vec }

type Connection = Vec * Vec

type PathSet =
    { Paths: Path list
      Connections: Connection Set }

type IslandOptions = PathSet list

type Island =
    { Positions: Vec Set
      OpenEnds: Vec list }

module Tile =
    let tiles =
        [ '#', []
          '.', [ Dir.Right; Dir.Down; Dir.Left; Dir.Up ]
          '|', [ Dir.Up; Dir.Down ]
          '-', [ Dir.Left; Dir.Right ]
          'F', [ Dir.Down; Dir.Right ]
          '7', [ Dir.Down; Dir.Left ]
          'L', [ Dir.Up; Dir.Right ]
          'J', [ Dir.Up; Dir.Left ] ]

    let dirs = tiles |> Map

    let accessibleFrom =
        Dir.all
        |> List.map (fun d -> Dir.opposite d, tiles |> List.filter (snd >> List.contains d) |> List.map fst |> Set)
        |> Map

    let replacements =
        tiles
        |> List.choose (fun (tile, dirs) -> if dirs.Length = 2 then Some(Set dirs, tile) else None)
        |> Map

module TileTime =
    let times = Map [ '#', 0; '.', 0; '|', 2; '-', 3; 'F', 5; '7', 7; 'L', 11; 'J', 13 ]

    let positionFactor p = 1 + p.Y + 1000 * p.X

    let tile (p, tile) = times.[tile] * positionFactor p

    let grid = Grid.entries >> Seq.sumBy (tile >> int64)

let findConnectingDirs allowOpen grid p =
    Tile.dirs.[Grid.get grid p]
    |> List.filter (fun dir ->
        match p + dir |> Grid.tryGet grid with
        | Some tile -> (allowOpen || tile <> '.') && Set.contains tile Tile.accessibleFrom.[dir]
        | None -> false)

let tryFindReplacement grid p =
    Map.tryFind (findConnectingDirs false grid p |> Set) Tile.replacements
    |> Option.orElse (Map.tryFind (findConnectingDirs true grid p |> Set) Tile.replacements)

let replaceTiles grid =
    let mutable found = true

    while found do
        found <- false

        for p, _ in Grid.entries grid |> Seq.filter (snd >> ((=) '.')) do
            match tryFindReplacement grid p with
            | Some newTile ->
                Grid.set grid p newTile // Mutates!
                found <- true
            | None -> ()

let pathTiles grid path =
    [ 1 .. List.length path - 2 ]
    |> List.map (fun i -> i, path.[i])
    |> List.filter (fun (_, p) -> Grid.get grid p = '.')
    |> List.map (fun (i, p) ->
        let fromDir = path.[i - 1] - path.[i] |> Dir.fromVec
        let toDir = path.[i + 1] - path.[i] |> Dir.fromVec

        p, Tile.replacements[Set [ fromDir; toDir ]])

let setPath grid (path: Path) =
    let startFrom = path.End1 + (findConnectingDirs false grid path.End1 |> List.head)
    let endAt = path.End2 + (findConnectingDirs false grid path.End2 |> List.head)

    [ startFrom ] @ path.Positions @ [ endAt ]
    |> pathTiles grid
    |> List.iter (fun (p, tile) -> Grid.set grid p tile)

let setPaths grid = List.iter (setPath grid)

let findOpenEnds grid =
    Grid.keys grid
    |> Seq.filter (fun p -> Grid.get grid p = '.' && findConnectingDirs false grid p |> List.length = 1)
    |> Seq.toList

let findOtherEnd grid start =
    let findNext prev current =
        findConnectingDirs true grid current
        |> List.map (fun d -> current + d)
        |> List.tryFind ((<>) prev)

    let rec follow prev current =
        match findNext prev current with
        | None -> current
        | Some p when Grid.get grid p = '.' -> p
        | Some p -> follow current p

    let first = start + (findConnectingDirs false grid start |> List.head)

    follow start first

let findExistingTraces grid =
    let openEnds = findOpenEnds grid
    let otherEnds = openEnds |> List.map (findOtherEnd grid)
    List.zip openEnds otherEnds |> Map

let islandPositions grid start =
    let rec loop visited current =
        let next =
            current
            |> List.collect (fun p ->
                Dir.all
                |> List.map ((+) p)
                |> List.filter (fun np -> Grid.tryGet grid np |> Option.defaultValue ' ' = '.'))
            |> List.filter (fun np -> not <| List.contains np visited)
            |> List.distinct

        match next with
        | [] -> visited
        | _ -> loop (visited @ next) next

    loop [ start ] [ start ]

let stepPath paths current =
    match paths |> List.tryFind (_.End1 >> (=) current), paths |> List.tryFind (_.End2 >> (=) current) with
    | Some path, _ -> Some path.End2
    | _, Some path -> Some path.End1
    | None, None -> None

let stepPathAndTrace paths traces =
    stepPath paths >> Option.map (fun step -> step, Map.find step traces)

let isLooping visited step1 step2 =
    List.contains step1 visited || List.contains step2 visited

let isPathSetLooping traces pathSet =
    let rec loop (visited: Vec list) =
        match stepPathAndTrace pathSet.Paths traces visited[0] with
        | Some(step1, step2) ->
            if isLooping visited step1 step2 then
                true
            else
                loop (step2 :: step1 :: visited)
        | None -> false

    loop [ pathSet.Paths[0].End1 ]

let isPathSetCovering islandPositions pathSet =
    pathSet.Paths |> List.sumBy (_.Positions >> List.length) = (islandPositions.Positions |> Set.count)

let findIslandOptions traces (island: Island) =
    let rec buildPathSetPaths (covered: Vec list) (path: Vec list) =
        let current = List.head path

        if Map.containsKey current traces && path.Length > 1 then
            if List.contains (Map.find current traces) path then
                []
            else
                [ { Positions = path
                    End1 = List.head path
                    End2 = List.last path } ]
        else
            let newCovered = covered @ [ current ]

            Dir.all
            |> List.map ((+) current)
            |> List.filter (fun p -> not <| List.contains p newCovered)
            |> List.filter (fun p -> Set.contains p island.Positions)
            |> List.collect (fun p -> buildPathSetPaths newCovered (p :: path))

    let rec buildPaths (pathSet: PathSet) : IslandOptions =
        let covered = pathSet.Paths |> List.collect _.Positions

        match island.OpenEnds |> List.tryFind (fun p -> not <| List.contains p covered) with
        | None ->
            if isPathSetLooping traces pathSet || not (isPathSetCovering island pathSet) then
                []
            else
                [ pathSet ]
        | Some start ->
            match buildPathSetPaths covered [ start ] with
            | [] -> []
            | options ->
                options
                |> List.collect (fun path ->
                    { Paths = pathSet.Paths @ [ path ]
                      Connections = Set.union pathSet.Connections (Set [ path.End1, path.End2; path.End2, path.End1 ]) }

                    |> buildPaths)

    buildPaths { Paths = []; Connections = Set.empty }
    |> List.distinctBy _.Connections

let formIslands grid traces =
    let rec loop =
        function
        | [] -> []
        | start :: rest ->
            let positions = islandPositions grid start

            let island =
                { Positions = Set positions
                  OpenEnds = positions |> List.filter (fun p -> Map.keys traces |> Seq.contains p) }

            island :: loop (rest |> List.filter (fun p -> not <| List.contains p positions))

    loop (Map.keys traces |> List.ofSeq)

let findValidPath traces allIslandOptions =
    let rec loop (paths: Path list) (remaining: IslandOptions list) (visited: Vec list) =
        let findPathSet p =
            remaining
            |> List.partition (fun ao -> ao[0].Paths |> List.exists (fun path -> path.End1 = p || path.End2 = p))

        match visited with
        | [] -> failwith "Visited list is empty"
        | current :: _ ->
            match stepPathAndTrace paths traces current with
            | Some(step1, step2) ->
                if isLooping visited step1 step2 then
                    if visited.Length >= Map.count traces - 1 then
                        Some paths
                    else
                        None
                else
                    loop paths remaining (step2 :: step1 :: visited)
            | None ->
                let options, newRemaining = findPathSet current

                options[0]
                |> List.tryPick (fun pathSet -> loop (pathSet.Paths @ paths) newRemaining visited)

    loop [] allIslandOptions [ Map.keys traces |> Seq.head ]
    |> Option.defaultWith (fun () -> failwith "No valid path found")

let findAllIslandOptions grid traces =
    formIslands grid traces |> List.map (findIslandOptions traces)

let rec simplifyGrid grid =
    let simplePaths =
        findAllIslandOptions grid (findExistingTraces grid)
        |> List.collect (fun ao -> if List.length ao = 1 then ao[0].Paths else [])

    if simplePaths.Length <> 0 then
        setPaths grid simplePaths
        simplifyGrid grid

let figurePath grid =
    let traces = findExistingTraces grid

    findAllIslandOptions grid traces |> findValidPath traces

let solve (input: string array) =
    let grid = Grid.fromRows input

    grid |> replaceTiles

    let time1 = TileTime.grid grid

    simplifyGrid grid
    figurePath grid |> setPaths grid

    time1, TileTime.grid grid

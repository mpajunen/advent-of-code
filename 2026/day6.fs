module Year2026.Day6

open Vec2

let parseLight (input: string) =
    match input.Split '-' with
    | [| id; connections |] -> int id, connections.Split ',' |> Array.map int
    | _ -> failwithf "Invalid input: %s" input

let lightConnections (id, connections) =
    Array.append (connections |> Array.map (fun cid -> id, cid)) (connections |> Array.map (fun cid -> cid, id))

let allConnections =
    Array.collect lightConnections
    >> Array.distinct
    >> Array.groupBy fst
    >> Array.map (fun (id, connections) -> id, connections |> Array.map snd)

let findCorners =
    Array.filter (fun (_, conns) -> Array.length conns = 2)
    >> Array.map fst
    >> Array.toList

let findDistancesFrom connections start =
    let connectionMap = connections |> Map

    let mutable distances = Map.empty

    let findNext =
        Array.collect (fun current -> Map.find current connectionMap)
        >> Array.filter (fun n -> not (Map.containsKey n distances))
        >> Array.distinct

    let rec findAll distance frontier =
        if Array.isEmpty frontier then
            distances
        else
            for current in frontier do
                distances <- Map.add current distance distances

            frontier |> findNext |> findAll (distance + 1)

    findAll 0 (start |> List.toArray)

type Alignment = { Id: int; Position: Vec }

let orienting =
    [ { Id = 1
        Position = { X = 47; Y = 30 } }
      { Id = 2
        Position = { X = 29; Y = 59 } }
      { Id = 3
        Position = { X = 56; Y = 35 } } ]

let cornerAlign = [ 1, 1; -1, 1; 1, -1; -1, -1 ] // top-left, top-right, bottom-left, bottom-right

let isCornerMatch (mx, my) cornerDistances =
    orienting
    |> List.map (fun a -> mx * a.Position.X + my * a.Position.Y - Map.find a.Id cornerDistances)
    |> List.distinct
    |> List.length = 1

let findSideDistance sideLength corner1 corner2 distances =
    (Map.find corner1 distances + Map.find corner2 distances - sideLength - 1) / 2

let findOffset side distances (alignedCorners: int list) =
    { X = findSideDistance side alignedCorners.[0] alignedCorners.[2] distances
      Y = findSideDistance side alignedCorners.[0] alignedCorners.[1] distances }

let findTarget connections corners cornerDistances =
    let size = Map.count cornerDistances
    let side = int (sqrt (float size))

    let eachCornerDistances =
        corners |> List.map (fun c -> c, findDistancesFrom connections [ c ])

    let alignedCorners =
        cornerAlign
        |> List.map (fun align -> eachCornerDistances |> List.find (snd >> isCornerMatch align) |> fst)

    let distances1 = findDistancesFrom connections [ 1 ]
    let topLeft = orienting[0].Position - findOffset side distances1 alignedCorners

    let distancesTarget = findDistancesFrom connections [ 2026 ]

    topLeft + findOffset side distancesTarget alignedCorners

let solve (input: string array) =
    let connections = input |> Array.map parseLight |> allConnections

    let corners = findCorners connections
    let cornerDistances = findDistancesFrom connections corners

    let center = cornerDistances |> Map.toList |> List.maxBy snd |> fst
    let target = findTarget connections corners cornerDistances

    center, target.toString

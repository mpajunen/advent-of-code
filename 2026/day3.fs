module Year2026.Day3

open Vec2

let corners p size rotation =
    [| { X = p.X + size; Y = p.Y + rotation }
       { X = p.X - rotation; Y = p.Y + size }
       { X = p.X + size - rotation
         Y = p.Y + size + rotation } |]

let squareCount rotate grid =
    let gridMax = Grid.size grid - { X = 1; Y = 1 }

    let sizeMax p = min (gridMax.X - p.X) (gridMax.Y - p.Y)

    let rotationMax p size =
        if rotate then min p.X (gridMax.Y - p.Y - size) else 0

    let isSquare = Array.forall (fun p -> Grid.get grid p = '#')

    let cellCount p value =
        let sizeCount size =
            [| 0 .. rotationMax p size |]
            |> Array.filter (corners p size >> isSquare)
            |> Array.length

        match value with
        | '#' -> [ 1 .. sizeMax p ] |> List.sumBy sizeCount
        | _ -> 0

    grid |> Grid.mapi cellCount |> Grid.values |> Seq.sum

let solve =
    DayUtils.solveDay (fun input ->
        let grid = input |> Grid.fromRows

        let result1 = grid |> squareCount false
        let result2 = grid |> squareCount true

        result1, result2, 343, 1413)

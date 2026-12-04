module Year2026.Day4

let uniqueColors = Array.distinct >> Array.filter ((<>) '?')

let isRepeatingLength (barcode: char[]) length =
    let offsetColorCount offset =
        [| for i in offset..length .. barcode.Length - 1 -> barcode.[i] |]
        |> uniqueColors
        |> Array.length

    [ 0 .. length - 1 ] |> List.forall (fun offset -> offsetColorCount offset <= 1)

let shortestLength (barcode: char[]) =
    [ 1 .. barcode.Length ] |> List.find (isRepeatingLength barcode)

let solve =
    DayUtils.solveDay (fun input ->
        let barcodes = input |> Array.map Seq.toArray

        let result1 = barcodes |> Array.sumBy shortestLength
        let result2 = barcodes |> Array.concat |> shortestLength

        result1, result2, 8046, 1855)

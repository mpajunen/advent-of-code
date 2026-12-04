module YearYYYY.DayN

let parseRow (row: string) = row

let solve =
    DayUtils.solveDay (fun input ->
        let inp = input |> Array.map parseRow

        let result1 = 0
        let result2 = 0

        result1, result2)

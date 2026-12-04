module Program =
    let getSolvers year =
        match year with
        | 2024 -> Year2024.Year.solvers
        | 2025 -> Year2025.Year.solvers
        | 2026 -> Year2026.Year.solvers
        | _ -> failwith $"Invalid year: {year}"

    let runDay (year, day) =
        match getSolvers year |> Array.tryItem (day - 1) with
        | Some solve -> solve (year, day)
        | None -> printfn "No solution for %d day %d." year day

    let runYear year =
        for day in 1 .. getSolvers year |> Array.length do
            printfn "----------------------------------------"
            printfn "%d: Day %d" year day
            runDay (year, day)

    let getYearParams =
        function
        | [ year ] -> int year
        | _ -> System.DateTime.Now.Year - (if System.DateTime.Now.Month = 12 then 0 else 1)

    let getDayParams =
        function
        | day :: rest -> getYearParams rest, int day
        | _ -> getYearParams [], System.DateTime.Now.Day

    [<EntryPoint>]
    let main argv =
        match argv |> Array.toList with
        | "day" :: rest -> getDayParams rest |> runDay
        | "year" :: rest -> getYearParams rest |> runYear
        | _ -> printfn $"Usage: day <year> <day>\n       year <year>"

        0

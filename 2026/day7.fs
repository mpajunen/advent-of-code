module Year2026.Day7

open Vec2

type Term = { Coefficient: int; Symbol: string }

type Equation = { Terms: Term list; Value: Vec }

let parseEq =
    function
    // A is at X,Y: A = (X,Y)
    | Input.ParseRegex "(.+) is at (.+),(\d+)" [ a; x; y ] ->
        { Terms = [ { Coefficient = 1; Symbol = a } ]
          Value = { X = int x; Y = int y } }
    // A is DX,DY from B: A - B = (DX,DY)
    | Input.ParseRegex "(.+) is \+?(.+),\+?(.+) from (.+)" [ a; dx; dy; b ] ->
        { Terms = [ { Coefficient = 1; Symbol = a }; { Coefficient = -1; Symbol = b } ]
          Value = { X = int dx; Y = int dy } }
    // A is between B and C: 2A - B - C = (0,0)
    | Input.ParseRegex "(.+) is between (.+) and (.+)" [ a; b; c ] ->
        { Terms =
            [ { Coefficient = 2; Symbol = a }
              { Coefficient = -1; Symbol = b }
              { Coefficient = -1; Symbol = c } ]
          Value = Vec.origin }
    | s -> failwithf "Unknown input: %s" s

let multiplyEq factor eq =
    { Terms =
        eq.Terms
        |> List.map (fun t ->
            { t with
                Coefficient = t.Coefficient * factor })
      Value = eq.Value * factor }

let divideEq factor eq =
    { Terms =
        eq.Terms
        |> List.map (fun t ->
            { t with
                Coefficient = t.Coefficient / factor })
      Value = eq.Value / factor }

let invertEq = multiplyEq -1

let combineTerms =
    List.groupBy (fun t -> t.Symbol)
    >> List.map (fun (symbol, ts) ->
        { Coefficient = ts |> List.sumBy (fun t -> t.Coefficient)
          Symbol = symbol })
    >> List.filter (fun t -> t.Coefficient <> 0)

let combineEqs a b =
    { Terms = a.Terms @ b.Terms |> combineTerms
      Value = a.Value + b.Value }

let combineBy a b symbol =
    let aTerm = a.Terms |> List.find (fun t -> t.Symbol = symbol)
    let bTerm = b.Terms |> List.find (fun t -> t.Symbol = symbol)

    let combined =
        combineEqs (multiplyEq bTerm.Coefficient a) (multiplyEq -aTerm.Coefficient b)

    let minCoefficient =
        combined.Terms |> List.map (fun t -> abs t.Coefficient) |> List.min

    let maxFactor =
        [ minCoefficient .. -1 .. 2 ]
        |> List.tryFind (fun f -> combined.Terms |> List.forall (fun t -> t.Coefficient % f = 0))

    match maxFactor with
    | Some factor -> divideEq factor combined
    | None -> combined

let findConnectedLocations allEqs symbol =
    let rec loop visited toVisit =
        match toVisit with
        | [] -> visited
        | s :: rest ->
            if List.contains s visited then
                loop visited rest
            else
                let connected =
                    allEqs
                    |> List.filter (fun eq -> eq.Terms |> List.exists (fun t -> t.Symbol = s))
                    |> List.collect (fun eq -> eq.Terms |> List.map (fun t -> t.Symbol))
                    |> List.distinct

                loop (s :: visited) (rest @ connected)

    loop [] [ symbol ]

let findConnectedEqs target eqs =
    let locations = findConnectedLocations eqs target |> Set

    eqs |> List.filter (fun eq -> Set.contains eq.Terms[0].Symbol locations)

let findTermCounts =
    List.collect (fun eq -> eq.Terms |> List.map (fun t -> t.Symbol))
    >> List.groupBy id
    >> List.map (fun (symbol, occurrences) -> symbol, List.length occurrences)

let tryAssignment eq solution =
    match eq.Terms |> List.tryFind (fun t -> t.Symbol = solution.Terms[0].Symbol) with
    | None -> eq
    | Some t -> combineBy eq solution t.Symbol

let makeAssignments solved eq = solved |> List.fold tryAssignment eq

let clean eq = divideEq eq.Terms[0].Coefficient eq

let findTermToCombine =
    findTermCounts
    >> List.filter (fun (_, count) -> count > 1)
    >> List.sortBy snd
    >> List.tryHead
    >> Option.map fst

let combineSomething eqs =
    match findTermToCombine eqs with
    | None -> eqs
    | Some symbol ->
        let toCombine, others =
            eqs
            |> List.partition (fun eq -> eq.Terms |> List.exists (fun t -> t.Symbol = symbol))

        match toCombine with
        | a :: b :: rest -> combineBy a b symbol :: (rest @ others)
        | _ -> eqs

let solveRound eqs =
    let solved, remaining = List.partition (fun eq -> eq.Terms.Length = 1) eqs

    (solved |> List.map clean)
    @ (remaining |> List.map (makeAssignments solved) |> combineSomething)

let rec solveEqs eqs =
    let newEqs = solveRound eqs

    if newEqs = eqs then newEqs else solveEqs newEqs

let solveTarget allEqs target =
    let solution = allEqs |> findConnectedEqs target |> solveEqs

    solution
    |> List.find (fun eq -> eq.Terms |> List.exists (fun t -> t.Symbol = target))
    |> _.Value.toString

let solve (input: string array) =
    let equations = input |> Array.map parseEq |> Array.toList

    solveTarget equations "SHOVEL", solveTarget equations "X"

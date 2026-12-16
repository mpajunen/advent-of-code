module Year2026.Day11

type Range = { Min: int64; Max: int64 }

let wideRange =
    { Min = -1E15 |> int64
      Max = 1E15 |> int64 }

type Operation =
    | Add of int64
    | SubFrom of int64

type Condition =
    | LessThan of int64
    | GreaterThan of int64

type Instruction =
    { Operation: Operation
      Condition: Range }

module Parse =
    let operation =
        function
        | Input.ParseRegex "acc \+ (.+)" [ v ] -> Add(int64 v)
        | Input.ParseRegex "(.+) - acc" [ v ] -> SubFrom(int64 v)
        | s -> failwithf "Unable to parse mutation: %s" s

    let condition =
        function
        | Input.ParseRegex "acc < (.+)" [ v ] ->
            { Min = System.Int64.MinValue
              Max = int64 v - 1L }
        | Input.ParseRegex "acc > (.+)" [ v ] ->
            { Max = System.Int64.MaxValue
              Min = int64 v + 1L }
        | s -> failwithf "Unable to parse condition: %s" s

    let instruction =
        function
        | Input.ParseRegex "acc = (.+) if (.+)" [ o; c ] ->
            { Operation = operation o
              Condition = condition c }
        | Input.ParseRegex "acc = (.+)" [ o ] ->
            { Operation = operation o
              Condition = wideRange }
        | s -> failwithf "Unable to parse row: %s" s

module Range =
    let length r = r.Max - r.Min + 1L

    let inside condition range =
        { Min = max range.Min condition.Min
          Max = min range.Max condition.Max }

    let outside condition range =
        { Min = max range.Min (condition.Max + 1L)
          Max = min range.Max (condition.Min - 1L) }

    let canCombine a b =
        a.Max >= b.Min - 1L && b.Max >= a.Min - 1L

    let combine a b =
        { Min = min a.Min b.Min
          Max = max a.Max b.Max }

    let tryCombine a b =
        if canCombine a b then Some(combine a b) else None

    let mergeMany =
        let rec merge merged remaining =
            match merged, remaining with
            | _, [] -> merged
            | [], r :: rs -> merge [ r ] rs
            | m :: ms, r :: rs ->
                match tryCombine m r with
                | Some combined -> merge (combined :: ms) rs
                | None -> merge (r :: merged) rs

        merge []

module Runner =
    let execOp n =
        function
        | Add value -> n + value
        | SubFrom value -> value - n

    let exec n { Operation = op; Condition = cond } =
        if n <= cond.Max && n >= cond.Min then execOp n op else n

    let execAll = Array.fold exec

module RevRunner =
    let execOp n =
        function
        | Add value -> n - value
        | SubFrom value -> value - n

    let execOpRange op range =
        let a, b = execOp range.Min op, execOp range.Max op

        { Min = min a b; Max = max a b }

    let exec { Operation = op; Condition = cond } range =
        [ range |> execOpRange op |> Range.inside cond; range |> Range.outside cond ]
        |> List.filter (fun r -> r.Min <= r.Max)

    let execAll initial instructions =
        [ { Min = initial; Max = initial } ]
        |> Array.foldBack (fun instr -> List.collect (exec instr) >> Range.mergeMany) instructions

let solve (input: string array) =
    let instructions = input |> Array.map Parse.instruction

    instructions |> Runner.execAll 2026, instructions |> RevRunner.execAll 2026 |> List.sumBy Range.length

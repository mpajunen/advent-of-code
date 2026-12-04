module Year2026.Year

open Year2026

let solvers =
    [| DayUtils.solveDay Day1.solve
       DayUtils.solveDay Day2.solve
       DayUtils.solveDay Day3.solve
       DayUtils.solveDay Day4.solve |]

module Year2025.Year

open Year2025

let solvers =
    [| DayUtils.solveDay Day1.solve
       DayUtils.solveDay Day2.solve
       DayUtils.solveDay Day3.solve
       DayUtils.solveDay Day4.solve
       DayUtils.solveDay Day5.solve
       DayUtils.solveDay Day6.solve
       DayUtils.solveDay Day7.solve
       DayUtils.solveDay Day8.solve
       DayUtils.solveDay Day9.solve
       DayUtils.solveDay Day10.solve
       DayUtils.solveDay Day11.solve
       DayUtils.solveDay Day12.solve |]

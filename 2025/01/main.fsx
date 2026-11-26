open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName

let processLine
  ((pos, endOnZero, clickedOnZero): int * int * int)
  (line: string)
  =
  let rotateDir = if line.[0] = 'L' then -1 else 1
  let fullRotateValue = System.Int32.Parse(line[1..])
  let fullTurns = fullRotateValue / 100
  let rotateValue = fullRotateValue % 100
  let value = pos + rotateValue * rotateDir
  let negativeOverflow = value < 0
  let movedOverZero = negativeOverflow && pos <> 0 || value > 100
  let value = value % 100

  // printf "%d + %d * %d (%d) (%b) -> %d" pos rotateDir rotateValue fullRotations overflow value

  let value = if negativeOverflow then value + 100 else value
  let countOnZero = if value = 0 then 1 else 0
  let countTouchedZero = fullTurns + if movedOverZero then 1 else 0

  // printfn " -- %d %d" simpleZero touchedZero
  value, endOnZero + countOnZero, clickedOnZero + countTouchedZero + countOnZero

let _, endOnZero, clickedOnZero = lines |> Seq.fold processLine (50, 0, 0)
printfn "zeroes P1: %d , P2: %d" endOnZero clickedOnZero

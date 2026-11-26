open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName

let linesAsLists = lines |> Seq.map (fun s -> s.ToCharArray()) |> Seq.toList

let values = [| -1; 0; 1 |]

let dirs =
  seq {
    for x in values do
      for y in values do
        if x <> 0 || y <> 0 then
          yield x, y
  }


let maxX = linesAsLists.[0].Length - 1
let maxY = linesAsLists.Length - 1


let hasRollOfPaper x y = linesAsLists.[y].[x] = '@'

let canBeMoved x y =
  dirs
  |> Seq.map (fun (x1, y1) -> x + x1, y + y1)
  |> Seq.filter (fun (x, y) -> x >= 0 && x <= maxX && y >= 0 && y <= maxY)
  |> Seq.filter (fun (x, y) -> hasRollOfPaper x y)
  |> Seq.length < 4


let mutable removedlastRun = true
let mutable firstRun = true
let mutable all = 0

while removedlastRun do

  let r =
    seq {
      for x = 0 to maxX do
        for y = 0 to maxY do
          yield x, y
    }
    |> Seq.filter (fun (x, y) -> hasRollOfPaper x y && canBeMoved x y)

  let l = r |> Seq.length
  all <- all + l

  let r2 = r |> Seq.toList

  for x, y in r2 do
    linesAsLists.[y].[x] <- 'x'

  removedlastRun <- l > 0

  if firstRun then
    firstRun <- false
    printfn "part 1: %d" all


printfn "part 2: %d" all

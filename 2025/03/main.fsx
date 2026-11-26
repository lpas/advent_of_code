open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName

let getJoltages (num) =
  lines
  |> Seq.map (fun line ->
    let length = line.Length
    let lineWithIndex = line |> Seq.mapi (fun index value -> index, value)

    seq { num - 1 .. -1 .. 0 }
    |> Seq.fold
      (fun (idx, str) remaining ->
        lineWithIndex
        |> Seq.skip (idx + 1)
        |> Seq.truncate (length - idx - 1 - remaining)
        |> Seq.maxBy snd
        |> fun (i, c) -> i, str + string c
      )
      (-1, "")
    |> snd
    |> System.Int64.Parse
  )
  |> Seq.sum

printfn " Part 1 %A" (getJoltages 2)
printfn " Part 2 %A" (getJoltages 12)

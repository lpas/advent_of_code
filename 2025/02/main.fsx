open System.Linq

let fileName = "input"

let readLine filePath =
  System.IO.File.ReadLines(filePath).First()

let line = readLine fileName

let isPart1InvalidId (num: int64) =
  let value = num.ToString()
  let len = value.Length

  if len % 2 <> 0 then
    false
  else
    value[0 .. len / 2 - 1] = value[len / 2 ..]

let isPart2InvalidId (num: int64) =
  let value = num.ToString()
  let length = value.Length

  seq { 1 .. length / 2 }
  |> Seq.tryFind (fun patternLength ->
    let pattern = value[0 .. patternLength - 1]

    length % patternLength = 0
    && seq { 0..patternLength .. length - patternLength }
       |> Seq.forall (fun startIndex ->
         value[startIndex .. startIndex + patternLength - 1] = pattern
       )
  )
  |> Option.isSome

let processLine (line: string) (isInvalidId: int64 -> bool) =
  line.Split ','
  |> Seq.collect (fun r ->
    match r.Split '-' with
    | [| s; e |] -> seq { System.Int64.Parse(s) .. System.Int64.Parse(e) }
    | _ -> Seq.empty
  )
  |> Seq.sumBy (fun num -> if isInvalidId num then num else 0)


printfn "part1 %d" (processLine line isPart1InvalidId)
printfn "part2 %d" (processLine line isPart2InvalidId)

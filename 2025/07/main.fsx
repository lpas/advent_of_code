open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName


let sPos = lines |> Seq.head |> Seq.findIndex (fun c -> c = 'S')

let folder (beams: Set<int>, splits: int) (line: string) =
  beams
  |> Seq.fold
    (fun (acc, split) beam ->
      if line.[beam] = '^' then
        acc |> Set.add (beam - 1) |> Set.add (beam + 1), split + 1
      else
        acc |> Set.add beam, split
    )
    (Set.empty, splits)

let initState: Set<int> * int = Set.empty.Add(sPos), 0
let _, splits = lines |> Seq.skip 1 |> Seq.fold folder initState

printfn "part1 %d" splits

let addValue key value acc =
  let count = acc |> Map.tryFind key |> Option.defaultValue 0L
  acc |> Map.add key (count + value)

let part2 =
  lines
  |> Seq.skip 1
  |> Seq.fold
    (fun beams line ->
      beams
      |> Map.fold
        (fun acc key value ->
          match line.[key] with
          | '^' -> acc |> addValue (key + 1) value |> addValue (key - 1) value
          | _ -> acc |> addValue key value
        )
        Map.empty
    )
    (Map.empty.Add(sPos, 1L))
  |> (fun m -> m.Values)
  |> Seq.sum


printfn "part2 %d" part2

open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName

let flip value =
  value |> Seq.map List.ofSeq |> List.ofSeq |> List.transpose

let columnAction numbers action =
  match action with
  | "+" -> numbers |> List.sum
  | "*" -> numbers |> List.fold (*) 1L
  | _ -> failwithf "only */+ allowed"

let part1 =
  lines
  |> Seq.map (fun line ->
    line.Split(' ', StringSplitOptions.RemoveEmptyEntries)
  )
  |> flip
  |> List.map (fun items ->
    let numbers =
      items
      |> List.take (items.Length - 1)
      |> List.map (fun item -> Int64.Parse(item))

    columnAction numbers (items |> List.last)
  )
  |> List.sum

printfn "part1 %d" part1

let rec SplitByColumns (items: (string list * string) seq) =
  let colIndex =
    items |> Seq.map (fun (_, line) -> line.Trim().IndexOf ' ') |> Seq.max

  if colIndex = -1 then
    items
    |> Seq.map (fun (list, line) ->
      line :: list |> List.rev (*reverse because we attach to top*) , ""
    )

  else
    SplitByColumns(
      items
      |> Seq.map (fun (list, line) ->
        let part1 = line.Substring(0, colIndex)
        let part2 = line.Substring(colIndex + 1)
        part1 :: list (*attach to top*) , part2
      )
    )

let part2 =
  SplitByColumns(lines |> Seq.map (fun line -> [], line))
  |> Seq.map (fun (list, _) -> list)
  |> flip
  |> List.map (fun items ->
    let numbers = items |> List.take (items.Length - 1)

    let topDownNumbers =
      seq { (numbers |> List.last).Length - 1 .. -1 .. 0 }
      |> Seq.map (fun index ->
        numbers
        |> List.choose (fun num ->
          let digit = num.[index]
          if digit = ' ' then None else Some digit
        )
        |> List.toArray
        |> String
        |> Int64.Parse
      )
      |> Seq.toList

    columnAction topDownNumbers ((items |> List.last).Trim())
  )
  |> Seq.sum

printfn "part2 %d" part2

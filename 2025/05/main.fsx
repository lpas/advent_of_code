open System
let fileName = "input"
let readLines filePath = System.IO.File.ReadLines(filePath)
let lines = readLines fileName

let isWithinRange (s, e) v = v >= s && v <= e

let rec reduceRanges (list: (int64 * int64) list) : (int64 * int64) list =
  let newList =
    list
    |> Seq.map (fun (cStart, cEnd) ->
      list
      |> Seq.filter (fun range ->
        isWithinRange range cStart || isWithinRange range cEnd
      )
      |> Seq.fold
        (fun (cMin, cMax) (rStart, rEnd) -> min cMin rStart, max cMax rEnd)
        (cStart, cEnd)
    )
    |> Seq.distinct
    |> Seq.toList

  if newList = list then newList else reduceRanges newList

let mergeRanges (ranges: (int64 * int64) list) : (int64 * int64) list =
  let sorted = ranges |> List.sortBy fst

  let folder acc (cStart, cEnd) =
    match acc with
    // If accumulator is empty, start a new merged range
    | [] -> [ (cStart, cEnd) ]
    // Peek at the last merged range
    | (mStart, mEnd) :: tail when cStart <= mEnd + 1L ->
      // Overlap found (or adjacent): Merge by extending the end
      let newEnd = max mEnd cEnd
      (mStart, newEnd) :: tail
    | _ ->
      // No overlap: Start a new merged range
      (cStart, cEnd) :: acc

  // The fold results in a reversed list, so reverse it back
  sorted |> List.fold folder [] |> List.rev



let emptyLineIndex =
  lines |> Seq.findIndex (fun line -> String.IsNullOrWhiteSpace line)

let freshIds =
  lines
  |> Seq.take emptyLineIndex
  |> Seq.map (fun v ->
    match v.Split '-' with
    | [| s; e |] -> System.Int64.Parse s, System.Int64.Parse e
  )
  |> Seq.toList

// let reducedRanges = reduceRanges freshIds
let reducedRanges = mergeRanges freshIds

printfn
  "part1: %d"
  (reducedRanges
   |> Seq.map (fun (rStart, rEnd) -> rEnd - rStart + 1L)
   |> Seq.sum)

let ids =
  lines
  |> Seq.skip (emptyLineIndex + 1)
  |> Seq.map (fun v -> Int64.Parse v)
  |> Seq.filter (fun v ->
    reducedRanges |> Seq.exists (fun range -> isWithinRange range v)
  )

printfn "part2: %d" (ids |> Seq.length)

open System
let fileName = "input"

let readLines filePath = System.IO.File.ReadLines(filePath)

let lines = readLines fileName

let shapes, regions =
  lines
  |> Seq.fold
    (fun (blocks, currentBlock) line ->
      if String.IsNullOrWhiteSpace line then
        List.rev currentBlock :: blocks, [] // we need to rev because pre prepend
      else
        blocks, line :: currentBlock
    )
    ([], [])
  |> fun (blocks, currentBlock) -> List.rev currentBlock :: blocks |> List.rev // rev because pre prepend
  |> fun blocks ->
      let shapes =
        blocks[0 .. blocks.Length - 2]
        |> Seq.map (fun shape ->
          let index = shape[0] |> fun str -> str.Trim ':' |> Int32.Parse
          let gridStrList = shape[1..]

          let grid =
            Array2D.create<bool>
              gridStrList.[0].Length
              gridStrList.Length
              false

          gridStrList
          |> Seq.iteri (fun y str ->
            str |> Seq.iteri (fun x c -> grid.[x, y] <- c = '#')
          )

          // index,
          grid
        )

      let regions =
        blocks[blocks.Length - 1]
        |> Seq.map (fun line ->
          let parts = line.Split ' '

          let size =
            parts[0]
            |> fun str ->
              (str.Trim ':').Split 'x'
              |> Seq.map (fun item -> Int32.Parse(item))
              |> Seq.toArray

          let quantity =
            parts[1 .. parts.Length - 2]
            |> Seq.map (fun i -> Int32.Parse(i))
            |> Seq.toArray

          size, quantity
        )

      shapes, regions

let r =
  regions
  |> Seq.filter (fun (size, quanitity) ->
    let regionsSums =
      shapes
      |> Seq.map (fun shape ->
        seq {
          for x in 0 .. (Array2D.length2 shape) - 1 do
            for y in 0 .. (Array2D.length1 shape) - 1 do
              if shape[x, y] then
                yield 1
        }
        |> Seq.sum
      )
      |> Seq.toArray

    let maxCells = size[0] * size[1]

    let minSpaceNeeded =
      quanitity
      |> Seq.mapi (fun index nums -> regionsSums[index] * nums)
      |> Seq.sum

    if maxCells < minSpaceNeeded then
      printfn "NO"
      false
    else
      printfn "OK %A %A" maxCells minSpaceNeeded
      true

  // true
  )

printfn "%A" (r |> Seq.length)

open System
let fileName = "input"

let readLines filePath = System.IO.File.ReadLines(filePath)

let lines = readLines fileName

type Point = { x: int64; y: int64 }

let area (p1: Point) (p2: Point) =
  (max p1.x p2.x - min p1.x p2.x + 1L) * (max p1.y p2.y - min p1.y p2.y + 1L)

let points =
  lines
  |> Seq.map (fun line ->
    match line.Split ',' with
    | [| x; y |] -> { x = Int64.Parse x; y = Int64.Parse y }
    | _ -> failwithf "wrong format"
  )
  |> Seq.toArray

let pointsWithArea =
  points
  |> Seq.mapi (fun index p1 ->
    points |> Seq.skip (index + 1) |> Seq.map (fun p2 -> p1, p2, area p1 p2)
  )
  |> Seq.concat
  |> Seq.toArray
  |> Array.sortByDescending (fun (_, _, area) -> area)

let _, _, part1 = pointsWithArea |> Array.head

printfn "Part 1 %d" part1

let transform set =
  set
  |> Set.toArray
  |> Array.sort
  |> Array.mapi (fun index value -> value, index + 1)
  |> Map.ofArray

let xValues, yValues =
  points
  |> Seq.fold
    (fun (xSet, ySet) p -> xSet |> Set.add p.x, ySet |> Set.add p.y)
    (Set.empty, Set.empty)
  |> fun (xSet, ySet) -> transform xSet, transform ySet

let pointsLength = points.Length
let maxX = pointsLength
let maxY = maxX
let field = Array2D.create<bool> (maxY + 1) (maxX + 1) false


// set perimeter
points
|> Array.iteri (fun index current ->
  let nextIndex = (index + 1) % pointsLength
  let next = points.[nextIndex]
  let x, y = xValues.[current.x], yValues.[current.y]
  let x2, y2 = xValues.[next.x], yValues.[next.y]

  field.[y, x] <- true

  if x = x2 then
    for i = min y y2 to max y y2 do
      field.[i, x] <- true
  else
    for i = min x x2 to max x x2 do
      field.[y, i] <- true
)



let hasTrue arr = arr |> Array.exists (fun v -> v = true)

let isInside (x, y) =
  let left = field.[y, 0 .. x - 1]
  let right = field.[y, x + 1 .. maxX]
  let top = field.[0 .. y - 1, x]
  let bottom = field.[y + 1 .. maxY, x]
  hasTrue left && hasTrue right && hasTrue top && hasTrue bottom

// fill inside
for y in 0..maxY do
  for x in 0..maxX do
    if field.[y, x] = false && isInside (x, y) then
      field[y, x] <- true



let part2 =
  pointsWithArea
  |> Array.find (fun (p1, p2, area) ->

    let minX = xValues.[min p1.x p2.x]
    let maxX = xValues.[max p1.x p2.x]
    let minY = yValues.[min p1.y p2.y]
    let maxY = yValues.[max p1.y p2.y]

    field.[minY..maxY, minX..maxX]
    |> Seq.cast<bool>
    |> Seq.forall (fun v -> v = true)
  )
  |> fun (_, _, area) -> area

printfn "part 2 %d" part2

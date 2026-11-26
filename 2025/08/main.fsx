open System
let fileName = "input"

let readLines filePath = System.IO.File.ReadLines(filePath)

let lines = readLines fileName

let itemsCount = if fileName = "input" then 1000 else 10

let square x = x * x

type Point = { x: int64; y: int64; z: int64 }

let distance (p1: Point) (p2: Point) =
  Math.Sqrt(
    float (square (p1.x - p2.x) + square (p1.y - p2.y) + square (p1.z - p2.z))
  )

let points =
  lines
  |> Seq.map (fun line ->
    match line.Split ',' with
    | [| x; y; z |] ->
      { x = Int64.Parse x
        y = Int64.Parse y
        z = Int64.Parse z }
    | _ -> failwithf "wrong format"
  )
  |> Seq.toList

let pointsWithDistance =
  points
  |> Seq.mapi (fun index p1 ->
    points
    |> Seq.skip (index + 1)
    |> Seq.map (fun p2 -> p1, p2, distance p1 p2)
  )
  |> Seq.concat
  |> Seq.toArray
  |> Array.sortBy (fun (_, _, distance) -> distance)



let updateList list p1 p2 =
  let matching, remaining =
    list |> List.partition (fun s -> Set.contains p1 s || Set.contains p2 s)

  match matching with
  | [ s1; s2 ] ->
    // both in different sets
    Set.union s1 s2 :: remaining
  | [ s1 ] -> s1.Add(p1).Add(p2) :: remaining
  | [] -> Set.empty.Add(p1).Add(p2) :: remaining
  | _ -> failwithf "should not happen / found in more than 2 sets"

let part1 =
  pointsWithDistance
  |> Array.take itemsCount
  |> Array.fold (fun list (p1, p2, _) -> updateList list p1 p2) []
  |> List.map (fun s -> s.Count)
  |> List.sortDescending
  |> List.take 3
  |> List.reduce (*)

printfn "part 1 %A" part1

let part2 =
  pointsWithDistance
  |> Array.scan
    (fun (list, _) (p1, p2, _) -> updateList list p1 p2, (p1, p2))
    ([], (points.[0], points.[0]))
  |> Seq.find (fun (l, _) -> //
    l.Length = 1 && l.[0].Count = points.Length
  )

let _, (p1, p2) = part2

printfn "part 2 %d" (p1.x * p2.x)

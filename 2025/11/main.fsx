open System
let fileName = "input"

let readLines filePath = System.IO.File.ReadLines(filePath)

let lines = readLines fileName

let devices =
  lines
  |> Seq.fold
    (fun map line ->
      //
      let parts = line.Split ' '
      let node = parts[0]

      let node = node[0 .. node.Length - 2]
      let output = parts[1..]

      map |> Map.add node output
    )
    Map.empty


// let part1 =
//   let queue = new Collections.Generic.Queue<string>()
//   queue.Enqueue "you"
//   let mutable counter = 0

//   while queue.Count > 0 do
//     let node = queue.Dequeue()

//     if node = "out" then
//       counter <- counter + 1
//     else
//       devices[node] |> Array.iter (fun item -> queue.Enqueue item)

//   counter

let part2 =
  let mutable i = 0
  let queue = new Collections.Generic.Queue<(string * string list)>()
  queue.Enqueue("svr", [])
  let mutable counter = 0
  let visited = new Collections.Generic.Dictionary<string, string list list>()
  let finished = new Collections.Generic.List<string list>()

  while queue.Count > 0 do
    i <- i + 1
    let node, items = queue.Dequeue()


    if node = "out" then
      finished.Add items
    // counter <- counter + 1
    else if not (visited.ContainsKey node) then
      // let item = devices[node][0]
      // queue.Enqueue(item, node :: items)
      visited[node] <- [ items ]

      devices[node]
      |> Array.iter (fun item -> queue.Enqueue(item, node :: items))
    else
      visited[node] <- items :: visited[node]

  visited
  |> Seq.filter (fun item -> item.Value.Length = 1)
  |> Seq.map (fun item -> item.Key)
  |> List.ofSeq
  |> List.iter (fun key -> visited.Remove(key) |> ignore)

  visited
  |> Seq.iter (fun item ->
    let key = item.Key

    let value =
      item.Value
      |> Seq.mapi (fun index list ->
        let index =
          list |> Seq.tryFindIndex (fun str -> visited.ContainsKey str)

        match index with
        | Some index -> list[0..index]
        | None -> list
      )
      |> Seq.toList

    visited[key] <- value
  )

  // let filtered =
  //   finished
  //   |> Seq.map (fun list ->
  //     list |> List.filter (fun item -> visited.ContainsKey item)
  //   )

  let filtered =
    finished
    |> Seq.map (fun list ->
      list
      |> Seq.rev
      |> Seq.fold
        (fun (dac, fft, list) item ->
          if visited.ContainsKey item then
            let k = visited[item]

            let dacInList =
              k
              |> Seq.filter (fun l -> l |> Seq.exists (fun i -> i = "dac"))
              |> Seq.length

            let fftInList =
              k
              |> Seq.filter (fun l -> l |> Seq.exists (fun i -> i = "fft"))
              |> Seq.length

            if dacInList > 0 || fftInList > 0 then
              printfn "HIER!!"

            if dacInList > 0 && fftInList > 0 then
              failwithf "FUCK!"

            let num =
              if dacInList > 0 then dacInList
              else if fftInList > 0 then fftInList
              else k.Length


            fft || fftInList > 0, dac || dacInList > 0, num :: list
          else
            fft || item = "fft", dac || item = "dac", 1 :: list

        // (false, false) 1
        )
        (false, false, [])
    )
    |> fun a ->
        printfn "%A" a
        a
    |> Seq.filter (fun (dac, fft, _) -> dac && fft)
    |> Seq.map (fun (_, _, list) ->
      list |> Seq.fold (fun (c: Int64) (i: int) -> c * int64 i) 1L
    )
    |> Seq.sum

  printfn "%A" finished
  printfn "%A" filtered

  visited
  |> Seq.iter (fun item ->
    // Prints: ( "csr", 1 )
    printfn "%A = %A " item.Key (item.Value |> Seq.toList)
  )

  counter

// printfn "part1 %A" part1
printfn "part2 %A" part2

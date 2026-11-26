open System
let fileName = "input"

let readLines filePath = System.IO.File.ReadLines(filePath)

let lines = readLines fileName


let parsedValues =
  lines
  |> Seq.map (fun line ->
    let items: string array = line.Split ' '
    let length = items.Length

    let indicatorLight = items.[0]

    let indicatorLight =
      indicatorLight[1 .. indicatorLight.Length - 2]
      |> Seq.map (fun c -> c = '#')
      |> Seq.toArray

    let buttonWirings =
      items.[1 .. length - 2]
      |> Seq.map (fun item ->
        (item[1 .. item.Length - 2]).Split ','
        |> Seq.map (fun num -> Int32.Parse num)
        |> Seq.toArray
      )
      |> Seq.toArray


    let joltage = items.[length - 1]

    let joltage =
      joltage[1 .. joltage.Length - 2].Split ','
      |> Seq.map (fun num -> Int32.Parse num)
      |> Seq.toArray



    indicatorLight, buttonWirings, joltage
  )
  |> Seq.toList



let part1 =
  parsedValues
  |> List.map (fun (indicatorLight, buttonWirings, _) ->
    let queue = Collections.Generic.Queue<(bool[] * int)>()
    queue.Enqueue((indicatorLight |> Array.map (fun _ -> false), 0))


    let pushButton (array: bool[]) (buttonWiring: int[]) =
      let nArray = array.[0..]

      buttonWiring
      |> Seq.iter (fun button -> nArray[button] <- not nArray[button])

      nArray


    let mutable breakFlag = false
    let mutable minDepth = 0

    while not breakFlag do
      let state, depth = queue.Dequeue()

      if state = indicatorLight then
        minDepth <- depth
        breakFlag <- true
      else
        buttonWirings
        |> Seq.iter (fun buttonWiring ->
          queue.Enqueue((pushButton state buttonWiring, depth + 1))
        )

    minDepth
  )
  |> Seq.sum

let part2 =
  parsedValues
  |> List.map (fun (_, buttonWirings, joltage) ->

    let pushButton (array: int[]) (buttonWiring: int[]) =
      let nArray = array.[0..]

      buttonWiring
      |> Seq.iter (fun button -> nArray[button] <- nArray[button] + 1)

      nArray

    let queue = Collections.Generic.Queue<(int[] * int)>()
    queue.Enqueue((joltage |> Array.map (fun _ -> 0), 0))

    let mutable breakFlag = false
    let mutable minDepth = 0

    let minReachable = Collections.Generic.Dictionary<string, int>()

    while not breakFlag do
      let state, depth = queue.Dequeue()

      // let a =
      //   state
      //   |> Seq.mapi (fun i s -> joltage[i] <= s)
      //   |> Seq.forall (fun i -> i)

      // if not a then
      let stateKey = String.concat "." (state |> Array.map (fun i -> string i))

      let mutable v = 0
      let found = minReachable.TryGetValue(stateKey, &v)


      if not found || depth < v then
        minReachable[stateKey] <- depth

        if state = joltage then
          minDepth <- depth
          breakFlag <- true
        else
          buttonWirings
          |> Seq.iter (fun buttonWiring ->
            queue.Enqueue((pushButton state buttonWiring, depth + 1))
          )

    // minReachable
    // |> Seq.iter (fun kvp ->
    //   // kvp is a KeyValuePair<'Key, 'Value> record
    //   printfn "Key: %A, Value: %d" kvp.Key kvp.Value
    // )

    // printfn "---------------"
    printfn "%d %d" minDepth minReachable.Count
    let filePath = "dictionary_output2.txt"

    // 2. Transform the dictionary into a sequence of strings (lines)
    let lines =
      minReachable
      |> Seq.map (fun kvp ->
        // Format the output line: Key=Value
        sprintf "%s=%d" kvp.Key kvp.Value
      )

    // 3. Write all lines to the file
    // IO.File.WriteAllLines(filePath, lines)

    minDepth

  )
  |> Seq.sum



printfn "part1 %d" part1
printfn "part2 %d" part2

namespace SimpleNeurons.Benchmark

open BenchmarkDotNet.Running
open System.Reflection

module Program =
    [<EntryPoint>]
    let main args =
        BenchmarkSwitcher.FromAssembly(Assembly.GetExecutingAssembly()).Run args
        |> ignore

        0 // Return an integer exit code

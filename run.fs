open RunHelpers
open RunHelpers.Shortcuts
open RunHelpers.Templates

[<RequireQualifiedAccess>]
module Config =
    let benchmarkProject = $"benchmark/SimpleNeurons.Benchmark.fsproj"
    let mainProject = $"src/SimpleNeurons/SimpleNeurons.fsproj"
    let projects = [ benchmarkProject; mainProject ]

module Task =
    let restore () =
        job {
            DotNet.toolRestore ()

            for project in Config.projects do
                DotNet.restore project
        }

    let build () =
        job {
            for project in Config.projects do
                DotNet.build project Debug
        }

    let run () = DotNet.run Config.mainProject

    let benchmark args =
        job {
            dotnet
                [ "run"
                  "--project"
                  Config.benchmarkProject
                  "-c"
                  "Release"
                  "--"
                  yield! args ]
        }

[<EntryPoint>]
let main args =
    args
    |> List.ofArray
    |> function
        | [ "restore" ] -> Task.restore ()
        | []
        | [ "build" ] ->
            job {
                Task.restore ()
                Task.build ()
            }
        | "benchmark" :: args -> Task.benchmark args
        | _ -> Job.error [ "Usage: dotnet run [<command>]"; "Look up available commands in run.fs" ]
    |> Job.execute

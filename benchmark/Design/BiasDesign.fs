namespace SimpleNeurons.Benchmark

open BenchmarkDotNet.Attributes
open MathNet.Numerics.LinearAlgebra
open System

type ExplicitBiasNet = (Matrix<double> * Vector<double>) list
type ExplicitBiasStructNet = (struct (Matrix<double> * Vector<double>)) list
type ImplicitBiasNet = Matrix<double> list

module ExplictBiasNet =
    let calculateOutput (net: ExplicitBiasNet) input =
        List.fold
            (fun input (weights, bias) ->
                let weightedInput = weights * input
                let output = weightedInput + bias
                output)
            input
            net

module ExplicitBiasStructNet =
    let calculateOutput (net: ExplicitBiasStructNet) input =
        List.fold
            (fun input (struct (weights, bias)) ->
                let weightedInput = weights * input
                let output = weightedInput + bias
                output)
            input
            net

module ImplicitBiasNet =
    let calculateOutput (net: ImplicitBiasNet) input =
        List.fold
            (fun input weights ->
                let weightedInput = weights * vector [| yield! (Vector.toArray input); 1. |]
                weightedInput)
            input
            net

type BiasDesignBenchmark() =
    let M = Matrix<double>.Build
    let V = Vector<double>.Build

    let random = Random 1

    let weights =
        [ for _ in 1..100 do
              M.DenseOfArray(Array2D.init 100 100 (fun _ _ -> random.NextDouble() * 100.0)) ]

    let biases =
        [ for _ in 1..100 do
              V.DenseOfArray(Array.init 100 (fun _ -> random.NextDouble() * 100.0)) ]

    let input = V.DenseOfArray(Array.init 100 (fun _ -> random.NextDouble() * 100.0))

    let net: ExplicitBiasNet = List.zip weights biases
    let structNet: ExplicitBiasStructNet = List.map (fun (w, b) -> struct (w, b)) net

    let implicitNet: ImplicitBiasNet =
        List.map
            (fun (w: Matrix<double>, b: Vector<double>) ->
                M.DenseOfArray(Array2D.init 100 101 (fun i j -> if j < 100 then w.[i, j] else b.[i])))
            net

    [<Benchmark>]
    member _.ExplicitBias() =
        ExplictBiasNet.calculateOutput net input

    [<Benchmark>]
    member _.ExplicitBiasStruct() =
        ExplicitBiasStructNet.calculateOutput structNet input

    [<Benchmark>]
    member _.ImplicitBias() =
        ImplicitBiasNet.calculateOutput implicitNet input

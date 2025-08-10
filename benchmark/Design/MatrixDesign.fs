namespace SimpleNeurons.Benchmark

open BenchmarkDotNet.Attributes
open FSharp.Stats
open MathNet.Numerics.LinearAlgebra.Double
open System

type MatrixBenchmark() =
    let random = Random 1

    let matrix1Rows = 1000
    let matrix1Cols = 500
    let matrix2Cols = 250

    let matrixValues =
        [| for _ in 1..matrix1Rows do
               [| for _ in 1..matrix1Cols do
                      yield random.NextDouble() * 100.0 |] |]

    let matrixValues2 =
        [| for _ in 1..matrix1Cols do
               [| for _ in 1..matrix2Cols do
                      yield random.NextDouble() * 100.0 |] |]

    let vectorValues =
        [| for _ in 1..matrix1Cols do
               yield random.NextDouble() * 100.0 |]

    let matrixArray2D =
        Array2D.init matrix1Rows matrix1Cols (fun i j -> matrixValues.[i].[j])

    let matrixArray2D2 =
        Array2D.init matrix1Cols matrix2Cols (fun i j -> matrixValues2.[i].[j])

    let matrixFSharpStats = matrix matrixValues
    let matrixFSharpStats2 = matrix matrixValues2
    let vectorFSharpStats = vector vectorValues

    let matrixMathNetNumerics = DenseMatrix.OfArray matrixArray2D
    let matrixMathNetNumerics2 = DenseMatrix.OfArray matrixArray2D2
    let vectorMathNetNumerics = DenseVector.OfArray vectorValues

    [<Benchmark>]
    member _.MatrixMultiplicationFSharpStats() =
        Matrix.mul matrixFSharpStats matrixFSharpStats2

    [<Benchmark>]
    member _.MatrixMultiplicationMathNetNumerics() =
        matrixMathNetNumerics * matrixMathNetNumerics2

    [<Benchmark>]
    member _.MatrixMultiplicationArray2D() =
        let result = Array2D.zeroCreate<float> matrix1Rows matrix2Cols

        for i in 0 .. matrix1Rows - 1 do
            for j in 0 .. matrix2Cols - 1 do
                for k in 0 .. matrix1Cols - 1 do
                    result.[i, j] <- result.[i, j] + matrixArray2D.[i, k] * matrixArray2D2.[k, j]

    [<Benchmark>]
    member _.VectorMultiplicationFSharpStats() =
        Matrix.mulV matrixFSharpStats vectorFSharpStats

    [<Benchmark>]
    member _.VectorMultiplicationMathNetNumerics() =
        matrixMathNetNumerics * vectorMathNetNumerics

    [<Benchmark>]
    member _.VectorMultiplicationArray2D() =
        let result = Array.zeroCreate<float> matrix1Rows

        for i in 0 .. matrix1Rows - 1 do
            for j in 0 .. matrix1Cols - 1 do
                result.[i] <- result.[i] + matrixArray2D.[i, j] * vectorValues.[j]

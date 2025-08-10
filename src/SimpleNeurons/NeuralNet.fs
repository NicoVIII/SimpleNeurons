namespace SimpleNeurons

open MathNet.Numerics.LinearAlgebra
open System

type Layer = {
    biases: Vector<double>
    weights: Matrix<double>
}

type NeuralNet = {
    activation: double -> double
    layers: Layer list
}

module ActivationFunction =
    let relu x = if x < 0.0 then 0.0 else x
    let sigmoid x = 1.0 / (1.0 + exp -x)
    let inline tanh x = Math.Tanh x

module Layer =
    let calculateOutput activation layer (input: Vector<double>) : Vector<double> =
        let { biases = b; weights = w } = layer
        w * input + b |> Vector.map activation

module NeuralNet =
    let calculateOutput net input =
        List.fold (fun input layer -> Layer.calculateOutput net.activation layer input) input net.layers

    let createRandom activation inputSize outputSize hiddenLayerSizes =
        let layers =
            let sizes = inputSize :: hiddenLayerSizes @ [ outputSize ]

            List.pairwise sizes
            |> List.map (fun (inSize, outSize) ->
                let weights = DenseMatrix.randomStandard outSize inSize
                let biases = DenseVector.randomStandard outSize
                { biases = biases; weights = weights })

        {
            activation = activation
            layers = layers
        }
